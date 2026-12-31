using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Mono.Cecil;
using Mono.Cecil.Cil;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("usage: asm_tool <inventory|refs|fix-fields|fix-access|fix-null|fix-current|dump|set-local|stub|retarget-ctor|fix-singleton|nop-range|fix-await-resets|fix-await-blocks> ...");
            return 2;
        }

        try
        {
            switch (args[0])
            {
                case "inventory":
                    Inventory(args[1], args.Length > 2 ? args[2] : null);
                    return 0;
                case "dump":
                    Dump(args[1], args[2], args[3]);
                    return 0;
                case "refs":
                    Refs(args[1]);
                    return 0;
                case "fix-fields":
                    FixFields(args[1], args.Length > 2 ? args[2] : args[1], args.Length > 3 && args[3] == "unity");
                    return 0;
                case "fix-access":
                    FixAccess(args[1], args.Length > 2 ? args[2] : args[1]);
                    return 0;
                case "fix-null":
                    FixNullComparisons(args[1], args.Length > 2 ? args[2] : args[1]);
                    return 0;
                case "fix-current":
                    FixCurrentNoFlow(args[1], args.Length > 2 ? args[2] : args[1]);
                    return 0;
                case "set-local":
                    SetLocalType(args[1], args[2], args[3], args[4], args[5]);
                    return 0;
                case "stub":
                    StubMethod(args[1], args[2], args[3]);
                    return 0;
                case "retarget-ctor":
                    RetargetConstructor(args[1], args[2], args[3], args[4]);
                    return 0;
                case "fix-singleton":
                    FixSingleton(args[1], args[2]);
                    return 0;
                case "nop-range":
                    NopRange(args[1], args[2], args[3], args[4], args[5]);
                    return 0;
                case "fix-await-resets":
                    FixAwaitResets(args[1], args[2], args[3]);
                    return 0;
                case "fix-await-blocks":
                    FixAwaitBlocks(args[1], args[2], args[3]);
                    return 0;
                default:
                    Console.Error.WriteLine("unknown command: " + args[0]);
                    return 2;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private static IEnumerable<TypeDefinition> AllTypes(ModuleDefinition module)
    {
        var stack = new Stack<TypeDefinition>(module.Types);
        while (stack.Count > 0)
        {
            var type = stack.Pop();
            yield return type;
            foreach (var nested in type.NestedTypes)
                stack.Push(nested);
        }
    }

    private static bool Calls(MethodDefinition method, string operandSubstring)
    {
        if (!method.HasBody) return false;
        return method.Body.Instructions.Any(i => i.Operand != null &&
            i.Operand.ToString().Contains(operandSubstring, StringComparison.Ordinal));
    }

    private static bool StartsWithThrow(MethodDefinition method, string typeName)
    {
        if (!method.HasBody) return false;
        foreach (var instruction in method.Body.Instructions)
        {
            if (instruction.OpCode == OpCodes.Nop) continue;
            if (instruction.OpCode == OpCodes.Newobj &&
                instruction.Operand is MethodReference ctor &&
                ctor.DeclaringType.FullName.Contains(typeName, StringComparison.Ordinal))
                return true;
            return false;
        }
        return false;
    }

    private static bool IsEmpty(MethodDefinition method)
    {
        if (!method.HasBody) return true;
        foreach (var instruction in method.Body.Instructions)
        {
            if (instruction.OpCode == OpCodes.Nop) continue;
            if (instruction.OpCode == OpCodes.Ret) return true;
            return false;
        }
        return true;
    }

    private static readonly Dictionary<string, (int Assemblies, int Types, int Methods, int NoBody, int Empty, int Note, int AnalysisThrow, int InvalidCast, int NotImpl, int UnityEditorRef)> Totals = new();

    private static void Inventory(string path, string outputPath)
    {
        var files = new List<string>();
        if (Directory.Exists(path))
            files.AddRange(Directory.GetFiles(path, "*.dll", SearchOption.AllDirectories));
        else
            files.Add(path);

        var rows = new List<string>();
        rows.Add("assembly\ttotal_types\ttotal_methods\tno_body\tempty_body\tnote_decompiler_issue\tanalysis_throw\tinvalid_cast_throw\tnot_implemented\tunityeditor_ref\tfile");
        var grand = new int[10];
        foreach (var file in files.OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
        {
            AssemblyDefinition asm;
            try { asm = AssemblyDefinition.ReadAssembly(file); }
            catch (Exception ex)
            {
                Console.Error.WriteLine("skip " + file + ": " + ex.Message);
                continue;
            }
            var types = AllTypes(asm.MainModule).ToList();
            var methods = types.SelectMany(t => t.Methods).ToList();
            int noBody = methods.Count(m => !m.HasBody);
            int empty = methods.Count(m => m.HasBody && IsEmpty(m));
            int note = methods.Count(m => Calls(m, "NoteDecompilerIssue"));
            int analysis = methods.Count(m => StartsWithThrow(m, "AnalysisFailedException"));
            int invalidCast = methods.Count(m => StartsWithThrow(m, "InvalidCastException"));
            int notImpl = methods.Count(m => StartsWithThrow(m, "NotImplementedException") || StartsWithThrow(m, "NotSupportedException"));
            bool unityEditor = asm.MainModule.AssemblyReferences.Any(r => r.Name.Contains("UnityEditor", StringComparison.Ordinal));
            var row = string.Join("\t", asm.Name.Name, types.Count, methods.Count, noBody, empty, note, analysis, invalidCast, notImpl, unityEditor ? 1 : 0, file);
            rows.Add(row);
            int[] values = { types.Count, methods.Count, noBody, empty, note, analysis, invalidCast, notImpl, unityEditor ? 1 : 0 };
            for (int i = 0; i < grand.Length; i++) grand[i] += values[i];
            asm.Dispose();
        }
        rows.Add(string.Join("\t", "TOTAL", grand[0], grand[1], grand[2], grand[3], grand[4], grand[5], grand[6], grand[7], grand[8], files.Count + " files"));
        string text = string.Join(Environment.NewLine, rows) + Environment.NewLine;
        if (outputPath == null) Console.Write(text);
        else { File.WriteAllText(outputPath, text, new UTF8Encoding(false)); Console.WriteLine("wrote " + outputPath); }
    }

    private static void Refs(string path)
    {
        using var asm = AssemblyDefinition.ReadAssembly(path);
        Console.WriteLine(asm.Name.FullName);
        foreach (var reference in asm.MainModule.AssemblyReferences)
            Console.WriteLine("  " + reference.FullName);
    }

    private static IEnumerable<TypeDefinition> AllTypesIncludingNested(TypeDefinition type)
    {
        yield return type;
        foreach (var nested in type.NestedTypes)
            foreach (var child in AllTypesIncludingNested(nested))
                yield return child;
    }

    private static readonly Dictionary<AssemblyDefinition, DefaultAssemblyResolver> ResolverByAssembly = new();

    private static AssemblyDefinition ReadAssembly(string path, string searchDirectory)
    {
        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(searchDirectory);
        var parameters = new ReaderParameters
        {
            AssemblyResolver = resolver,
            InMemory = true,
            ReadWrite = false,
        };
        var assembly = AssemblyDefinition.ReadAssembly(path, parameters);
        ResolverByAssembly[assembly] = resolver;
        return assembly;
    }

    private static void DisposeAssembly(AssemblyDefinition assembly)
    {
        assembly.Dispose();
        if (ResolverByAssembly.Remove(assembly, out var resolver))
            resolver.Dispose();
    }

    private static bool IsFrameworkAssembly(string name) =>
        name == "mscorlib" || name == "netstandard" || name.StartsWith("System.", StringComparison.Ordinal) ||
        name.StartsWith("Microsoft.", StringComparison.Ordinal) || name.StartsWith("Mono.", StringComparison.Ordinal) ||
        name.StartsWith("UnityEngine.", StringComparison.Ordinal) || name.StartsWith("UnityEditor.", StringComparison.Ordinal) ||
        name.StartsWith("Unity.", StringComparison.Ordinal);

    private static void WriteAssembly(AssemblyDefinition assembly, string inputPath, string outputPath)
    {
        bool inPlace = string.Equals(Path.GetFullPath(inputPath), Path.GetFullPath(outputPath), StringComparison.OrdinalIgnoreCase);
        string directory = Path.GetDirectoryName(outputPath)!;
        Directory.CreateDirectory(directory);
        string target = inPlace ? outputPath + ".asm_tool.tmp" : outputPath;
        assembly.Write(target);
        DisposeAssembly(assembly);
        if (!inPlace) return;

        Exception? last = null;
        for (int attempt = 0; attempt < 10; attempt++)
        {
            try
            {
                File.Move(target, outputPath, true);
                return;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                last = ex;
                Thread.Sleep(200);
            }
        }

        try
        {
            File.Copy(target, outputPath, true);
            File.Delete(target);
        }
        catch
        {
            throw last!;
        }
    }

    private static readonly HashSet<string> InstanceFieldsToExpose = new(StringComparer.Ordinal)
    {
        "Uncapped.VariableRegister::_aiProgramDllConfigIndex",
        "Uncapped.VariableRegister::_simulationDllConfigIndex",
        "Uncapped.ExceptionHandler/ExceptionInterceptionLogHandler::_oldLogHandler",
        "System.String::_stringLength",
        "System.Threading.Thread::internal_thread",
        "System.Threading.InternalThread::state",
        "Doozy.Runtime.Nody.FlowController::Flow",
        "System.Runtime.CompilerServices.AsyncVoidMethodBuilder::m_synchronizationContext",
        "Uncapped.UnitType::_name",
        "Uncapped.UnitType::_unitDefinition",
        "UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle`1::m_InternalOp",
    };

    private static readonly HashSet<string> MethodsToExpose = new(StringComparer.Ordinal)
    {
        "Vuplex.WebView.Internal.WebPluginFactory::_addPlugin",
        "System.Collections.Generic.HashSet`1::AddIfNotPresent",
        "Uncapped.VariableRegister::LoadInternal",
        "System.Runtime.CompilerServices.AsyncVoidMethodBuilder::NotifySynchronizationContextOfCompletion",
        "System.Runtime.CompilerServices.TaskAwaiter::HandleNonSuccessAndDebuggerNotification",
        "Uncapped.AssetMemoryExtension::LoadUnitAsset_Internal",
        "Uncapped.RGameInit/<>c::<Start>b__20_0",
        "Uncapped.RGameInit::StartInitializationRecording",
        "Uncapped.RGameInit::StopInitializationRecording",
    };

    private static void FixAccess(string inputDirectory, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        int assemblies = 0, fields = 0, methods = 0;
        foreach (string input in Directory.GetFiles(inputDirectory, "*.dll").OrderBy(f => f))
        {
            string name = Path.GetFileNameWithoutExtension(input);
            bool isUnityCore = name == "UnityEngine.CoreModule";
            bool isMscorlib = name == "mscorlib";
            bool isSystemAssembly = name.StartsWith("System.", StringComparison.Ordinal);
            bool isUnityAssembly = name.StartsWith("Unity.", StringComparison.Ordinal);
            if (IsFrameworkAssembly(name) && !isUnityCore && !isMscorlib && !isSystemAssembly && !isUnityAssembly)
            {
                if (!string.Equals(input, Path.Combine(outputDirectory, Path.GetFileName(input)), StringComparison.OrdinalIgnoreCase))
                    File.Copy(input, Path.Combine(outputDirectory, Path.GetFileName(input)), true);
                continue;
            }

            AssemblyDefinition assembly;
            try { assembly = ReadAssembly(input, inputDirectory); }
            catch (Exception ex) { Console.Error.WriteLine("skip " + input + ": " + ex.Message); continue; }

            int changed = 0, changedMethods = 0;
            foreach (var type in AllTypes(assembly.MainModule))
            {
                foreach (var field in type.Fields)
                {
                    bool expose;
                    if (isUnityCore || isMscorlib || isSystemAssembly || isUnityAssembly)
                    {
                        expose = InstanceFieldsToExpose.Contains(type.FullName + "::" + field.Name);
                    }
                    else
                    {
                        expose = field.IsStatic ||
                                 type.Name.StartsWith("<", StringComparison.Ordinal) ||
                                 InstanceFieldsToExpose.Contains(type.FullName + "::" + field.Name);
                    }

                    if (!expose || field.IsPublic) continue;
                    field.Attributes = (field.Attributes & ~FieldAttributes.FieldAccessMask) | FieldAttributes.Public;
                    changed++;
                }

                foreach (var method in type.Methods)
                {
                    if (method.IsPublic) continue;
                    if (!MethodsToExpose.Contains(type.FullName + "::" + method.Name)) continue;
                    method.Attributes = (method.Attributes & ~MethodAttributes.MemberAccessMask) | MethodAttributes.Public;
                    changedMethods++;
                }
            }

            if (changed == 0 && changedMethods == 0)
            {
                DisposeAssembly(assembly);
                if (!string.Equals(input, Path.Combine(outputDirectory, Path.GetFileName(input)), StringComparison.OrdinalIgnoreCase))
                    File.Copy(input, Path.Combine(outputDirectory, Path.GetFileName(input)), true);
                continue;
            }

            assemblies++;
            fields += changed;
            methods += changedMethods;
            WriteAssembly(assembly, input, Path.Combine(outputDirectory, Path.GetFileName(input)));
            Console.WriteLine($"access {name}: {changed} fields, {changedMethods} methods");
        }
        Console.WriteLine($"fix-access: {assemblies} assemblies, {fields} fields, {methods} methods");
    }

    private static void FixFields(string inputDirectory, string outputDirectory, bool includeUnity)
    {
        Directory.CreateDirectory(outputDirectory);
        int assemblies = 0, fields = 0;
        foreach (string input in Directory.GetFiles(inputDirectory, "*.dll").OrderBy(f => f))
        {
            string name = Path.GetFileNameWithoutExtension(input);
            bool isUnityCore = name == "UnityEngine.CoreModule";
            if (IsFrameworkAssembly(name) && !(includeUnity && isUnityCore))
            {
                if (!string.Equals(input, Path.Combine(outputDirectory, Path.GetFileName(input)), StringComparison.OrdinalIgnoreCase))
                    File.Copy(input, Path.Combine(outputDirectory, Path.GetFileName(input)), true);
                continue;
            }

            AssemblyDefinition assembly;
            try { assembly = ReadAssembly(input, inputDirectory); }
            catch (Exception ex) { Console.Error.WriteLine("skip " + input + ": " + ex.Message); continue; }

            int changed = 0;
            foreach (var type in AllTypes(assembly.MainModule))
            {
                foreach (var field in type.Fields)
                {
                    if (isUnityCore)
                    {
                        if (type.FullName != "UnityEngine.Object" || field.Name != "m_CachedPtr") continue;
                    }
                    if (field.IsPublic) continue;
                    field.Attributes = (field.Attributes & ~FieldAttributes.FieldAccessMask) | FieldAttributes.Public;
                    changed++;
                }
            }

            if (changed == 0)
            {
                DisposeAssembly(assembly);
                if (!string.Equals(input, Path.Combine(outputDirectory, Path.GetFileName(input)), StringComparison.OrdinalIgnoreCase))
                    File.Copy(input, Path.Combine(outputDirectory, Path.GetFileName(input)), true);
                continue;
            }

            assemblies++;
            fields += changed;
            string output = Path.Combine(outputDirectory, Path.GetFileName(input));
            WriteAssembly(assembly, input, output);
            Console.WriteLine($"fields {name}: {changed}");
        }
        Console.WriteLine($"fix-fields: {assemblies} assemblies, {fields} fields");
    }

    private static bool IsZeroConstant(Instruction instruction) =>
        instruction.OpCode == OpCodes.Ldc_I4_0 ||
        (instruction.OpCode == OpCodes.Ldc_I4 && instruction.Operand is int i && i == 0) ||
        (instruction.OpCode == OpCodes.Ldc_I4_S && instruction.Operand is sbyte sb && sb == 0) ||
        (instruction.OpCode == OpCodes.Ldc_I8 && instruction.Operand is long l && l == 0);

    private static bool IsReferenceType(TypeReference? type) => type != null && !type.IsValueType && type.MetadataType != MetadataType.Void;

    private static bool IsReferenceProducer(Instruction instruction, MethodDefinition method)
    {
        switch (instruction.OpCode.Code)
        {
            case Code.Ldnull:
            case Code.Ldstr:
            case Code.Castclass:
            case Code.Isinst:
            case Code.Ldind_Ref:
                return true;
            case Code.Ldloc:
            case Code.Ldloc_S:
                return instruction.Operand is VariableDefinition variable && IsReferenceType(variable.VariableType);
            case Code.Ldloc_0:
            case Code.Ldloc_1:
            case Code.Ldloc_2:
            case Code.Ldloc_3:
                int index = instruction.OpCode.Code - Code.Ldloc_0;
                return index < method.Body.Variables.Count && IsReferenceType(method.Body.Variables[index].VariableType);
            case Code.Ldarg:
            case Code.Ldarg_S:
                return instruction.Operand is ParameterDefinition parameter && IsReferenceType(parameter.ParameterType);
            case Code.Ldarg_0:
                return method.HasThis && IsReferenceType(method.DeclaringType);
            case Code.Ldarg_1:
            case Code.Ldarg_2:
            case Code.Ldarg_3:
                int parameterIndex = instruction.OpCode.Code - Code.Ldarg_1;
                if (method.HasThis) parameterIndex++;
                return parameterIndex < method.Parameters.Count && IsReferenceType(method.Parameters[parameterIndex].ParameterType);
            case Code.Ldfld:
            case Code.Ldsfld:
                return instruction.Operand is FieldReference field && IsReferenceType(field.FieldType);
            case Code.Call:
            case Code.Callvirt:
                return instruction.Operand is MethodReference called && IsReferenceType(called.ReturnType);
            case Code.Newobj:
                return instruction.Operand is MethodReference constructor && IsReferenceType(constructor.DeclaringType);
            default:
                return false;
        }
    }

    private static void FixNullComparisons(string inputDirectory, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        int assemblies = 0, patched = 0;
        foreach (string input in Directory.GetFiles(inputDirectory, "*.dll").OrderBy(f => f))
        {
            string name = Path.GetFileNameWithoutExtension(input);
            if (name == "mscorlib" || name == "netstandard" || name.StartsWith("System.", StringComparison.Ordinal) ||
                name.StartsWith("Microsoft.", StringComparison.Ordinal) || name.StartsWith("Mono.", StringComparison.Ordinal) ||
                name.StartsWith("UnityEngine.", StringComparison.Ordinal) || name.StartsWith("UnityEditor.", StringComparison.Ordinal) ||
                name.StartsWith("Unity.", StringComparison.Ordinal))
            {
                if (!string.Equals(input, Path.Combine(outputDirectory, Path.GetFileName(input)), StringComparison.OrdinalIgnoreCase))
                    File.Copy(input, Path.Combine(outputDirectory, Path.GetFileName(input)), true);
                continue;
            }

            AssemblyDefinition assembly;
            try { assembly = ReadAssembly(input, inputDirectory); }
            catch (Exception ex) { Console.Error.WriteLine("skip " + input + ": " + ex.Message); continue; }

            int changed = 0;
            foreach (var type in AllTypes(assembly.MainModule))
            {
                foreach (var method in type.Methods)
                {
                    if (!method.HasBody) continue;
                    var instructions = method.Body.Instructions;
                    for (int i = 2; i < instructions.Count; i++)
                    {
                        var comparison = instructions[i].OpCode;
                        bool isEquality = comparison == OpCodes.Ceq;
                        bool isUnsignedOrder = comparison == OpCodes.Cgt || comparison == OpCodes.Cgt_Un;
                        if (!isEquality && !isUnsignedOrder) continue;

                        int a = i - 1;
                        while (a >= 0 && instructions[a].OpCode == OpCodes.Nop) a--;
                        int b = a - 1;
                        while (b >= 0 && instructions[b].OpCode == OpCodes.Nop) b--;
                        if (a < 0 || b < 0) continue;

                        bool changedComparison = false;
                        if (IsZeroConstant(instructions[a]) && IsReferenceProducer(instructions[b], method))
                        {
                            instructions[a].OpCode = OpCodes.Ldnull;
                            instructions[a].Operand = null;
                            changedComparison = true;
                        }
                        else if (IsZeroConstant(instructions[b]) && IsReferenceProducer(instructions[a], method))
                        {
                            instructions[b].OpCode = OpCodes.Ldnull;
                            instructions[b].Operand = null;
                            changedComparison = true;
                        }

                        if (changedComparison)
                        {
                            if (comparison == OpCodes.Cgt) instructions[i].OpCode = OpCodes.Cgt_Un;
                            changed++;
                        }
                    }
                }
            }

            if (changed == 0)
            {
                DisposeAssembly(assembly);
                if (!string.Equals(input, Path.Combine(outputDirectory, Path.GetFileName(input)), StringComparison.OrdinalIgnoreCase))
                    File.Copy(input, Path.Combine(outputDirectory, Path.GetFileName(input)), true);
                continue;
            }

            assemblies++;
            patched += changed;
            WriteAssembly(assembly, input, Path.Combine(outputDirectory, Path.GetFileName(input)));
            Console.WriteLine($"null {name}: {changed}");
        }
        Console.WriteLine($"fix-null: {assemblies} assemblies, {patched} comparisons");
    }

    private static void FixCurrentNoFlow(string inputDirectory, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        int assemblies = 0, patched = 0;
        foreach (string input in Directory.GetFiles(inputDirectory, "*.dll").OrderBy(f => f))
        {
            string name = Path.GetFileNameWithoutExtension(input);
            if (name == "mscorlib" || name == "netstandard" || name.StartsWith("System.", StringComparison.Ordinal) ||
                name.StartsWith("Microsoft.", StringComparison.Ordinal) || name.StartsWith("Mono.", StringComparison.Ordinal) ||
                name.StartsWith("UnityEngine.", StringComparison.Ordinal) || name.StartsWith("UnityEditor.", StringComparison.Ordinal) ||
                name.StartsWith("Unity.", StringComparison.Ordinal))
            {
                if (!string.Equals(input, Path.Combine(outputDirectory, Path.GetFileName(input)), StringComparison.OrdinalIgnoreCase))
                    File.Copy(input, Path.Combine(outputDirectory, Path.GetFileName(input)), true);
                continue;
            }

            AssemblyDefinition assembly;
            try { assembly = ReadAssembly(input, inputDirectory); }
            catch (Exception ex) { Console.Error.WriteLine("skip " + input + ": " + ex.Message); continue; }

            int changed = 0;
            foreach (var type in AllTypes(assembly.MainModule))
            {
                foreach (var method in type.Methods)
                {
                    if (!method.HasBody) continue;
                    foreach (var instruction in method.Body.Instructions)
                    {
                        if (instruction.OpCode != OpCodes.Call && instruction.OpCode != OpCodes.Callvirt) continue;
                        if (instruction.Operand is not MethodReference called || called.Name != "get_CurrentNoFlow") continue;
                        var replacement = new MethodReference("get_Current", called.ReturnType, called.DeclaringType)
                        {
                            HasThis = false,
                            ExplicitThis = false,
                            CallingConvention = MethodCallingConvention.Default,
                        };
                        instruction.Operand = replacement;
                        changed++;
                    }
                }
            }

            if (changed == 0)
            {
                DisposeAssembly(assembly);
                if (!string.Equals(input, Path.Combine(outputDirectory, Path.GetFileName(input)), StringComparison.OrdinalIgnoreCase))
                    File.Copy(input, Path.Combine(outputDirectory, Path.GetFileName(input)), true);
                continue;
            }

            assemblies++;
            patched += changed;
            WriteAssembly(assembly, input, Path.Combine(outputDirectory, Path.GetFileName(input)));
            Console.WriteLine($"current {name}: {changed}");
        }
        Console.WriteLine($"fix-current: {assemblies} assemblies, {patched} calls");
    }

    private static TypeReference ResolveCoreType(ModuleDefinition module, string typeName) => typeName switch
    {
        "System.Boolean" => module.TypeSystem.Boolean,
        "System.Byte" => module.TypeSystem.Byte,
        "System.SByte" => module.TypeSystem.SByte,
        "System.Char" => module.TypeSystem.Char,
        "System.Int16" => module.TypeSystem.Int16,
        "System.UInt16" => module.TypeSystem.UInt16,
        "System.Int32" => module.TypeSystem.Int32,
        "System.UInt32" => module.TypeSystem.UInt32,
        "System.Int64" => module.TypeSystem.Int64,
        "System.UInt64" => module.TypeSystem.UInt64,
        "System.Single" => module.TypeSystem.Single,
        "System.Double" => module.TypeSystem.Double,
        "System.String" => module.TypeSystem.String,
        "System.Object" => module.TypeSystem.Object,
        "System.IntPtr" => module.TypeSystem.IntPtr,
        _ => ResolveModuleType(module, typeName),
    };

    private static TypeReference ResolveModuleType(ModuleDefinition module, string typeName)
    {
        var existing = module.GetTypeReferences().FirstOrDefault(t => t.FullName == typeName);
        if (existing != null) return module.ImportReference(existing);

        var local = module.GetType(typeName);
        if (local != null) return local;

        int split = typeName.LastIndexOf('.');
        string ns = split < 0 ? string.Empty : typeName.Substring(0, split);
        string name = split < 0 ? typeName : typeName.Substring(split + 1);
        return new TypeReference(ns, name, module, module.TypeSystem.CoreLibrary);
    }

    private static void SetLocalType(string path, string typeName, string methodName, string indexes, string newTypeName)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        var assembly = ReadAssembly(path, directory);
        var matches = AllTypes(assembly.MainModule)
            .Where(t => t.FullName == typeName || t.FullName.EndsWith("." + typeName, StringComparison.Ordinal))
            .SelectMany(t => t.Methods.Where(m => m.Name == methodName))
            .ToList();
        if (matches.Count == 0)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("method not found");
        }

        var type = ResolveCoreType(assembly.MainModule, newTypeName);
        foreach (var method in matches)
        {
            if (!method.HasBody) continue;
            foreach (string part in indexes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                int index = int.Parse(part);
                if (index < 0 || index >= method.Body.Variables.Count)
                    throw new ArgumentOutOfRangeException(nameof(indexes), "local index " + index + " out of range");
                method.Body.Variables[index].VariableType = type;
                Console.WriteLine($"local {index} of {method.DeclaringType.FullName}::{method.Name} -> {newTypeName}");
            }
        }

        WriteAssembly(assembly, path, path);
    }

    private static MethodReference MakeGetResult(TypeReference awaiterType, ModuleDefinition module)
    {
        TypeReference returnType;
        if (awaiterType is GenericInstanceType generic && generic.ElementType.FullName == "System.Runtime.CompilerServices.TaskAwaiter`1")
            returnType = generic.GenericArguments[0];
        else
            returnType = module.TypeSystem.Void;

        var reference = new MethodReference("GetResult", returnType, awaiterType)
        {
            HasThis = true,
        };
        return reference;
    }

    private static void FixAwaitBlocks(string path, string typeName, string methodName)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        var assembly = ReadAssembly(path, directory);
        var matches = AllTypes(assembly.MainModule)
            .Where(t => t.FullName == typeName || t.FullName.EndsWith("." + typeName, StringComparison.Ordinal))
            .SelectMany(t => t.Methods.Where(m => m.Name == methodName))
            .ToList();
        if (matches.Count == 0)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("method not found");
        }

        int blocks = 0;
        foreach (var method in matches)
        {
            if (!method.HasBody) continue;
            var body = method.Body;
            var calls = body.Instructions
                .Where(i => i.OpCode == OpCodes.Call && i.Operand is MethodReference mr &&
                            mr.Name == "HandleNonSuccessAndDebuggerNotification")
                .ToList();

            foreach (var call in calls)
            {
                var instructions = body.Instructions;
                int callIndex = instructions.IndexOf(call);
                if (callIndex <= 0) continue;
                var receiver = instructions[callIndex - 1];
                if (receiver.OpCode != OpCodes.Ldloc || receiver.Operand is not VariableDefinition local) continue;

                int startIndex = -1;
                for (int i = callIndex - 2; i >= 0 && i >= callIndex - 60; i--)
                {
                    var candidate = instructions[i];
                    if (candidate.OpCode == OpCodes.Ldstr && candidate.Operand is string text &&
                        text.Contains("Unmanaged memory load", StringComparison.Ordinal))
                    {
                        startIndex = i;
                        break;
                    }
                }
                if (startIndex < 0)
                {
                    Console.WriteLine($"no fake block start for call at IL_{call.Offset:x4}");
                    continue;
                }

                var awaiterType = local.VariableType;
                var getResult = MakeGetResult(awaiterType, assembly.MainModule);

                instructions[startIndex].OpCode = OpCodes.Ldloca;
                instructions[startIndex].Operand = local;

                var callTarget = instructions[startIndex + 1];
                callTarget.OpCode = OpCodes.Call;
                callTarget.Operand = getResult;

                for (int i = startIndex + 2; i <= callIndex; i++)
                {
                    instructions[i].OpCode = OpCodes.Nop;
                    instructions[i].Operand = null;
                }

                if (getResult.ReturnType.MetadataType != MetadataType.Void)
                {
                    var pop = Instruction.Create(OpCodes.Pop);
                    instructions.Insert(callIndex + 1, pop);
                }

                blocks++;
            }

            Console.WriteLine($"fixed {blocks} await block(s) in {method.DeclaringType.FullName}::{method.Name}");
        }

        WriteAssembly(assembly, path, path);
    }

    private static void FixAwaitResets(string path, string typeName, string methodName)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        var assembly = ReadAssembly(path, directory);
        var matches = AllTypes(assembly.MainModule)
            .Where(t => t.FullName == typeName || t.FullName.EndsWith("." + typeName, StringComparison.Ordinal))
            .SelectMany(t => t.Methods.Where(m => m.Name == methodName))
            .ToList();
        if (matches.Count == 0)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("method not found");
        }

        int changed = 0;
        foreach (var method in matches)
        {
            if (!method.HasBody) continue;
            var instructions = method.Body.Instructions;
            for (int i = 2; i < instructions.Count; i++)
            {
                var store = instructions[i];
                if (store.OpCode != OpCodes.Stfld || store.Operand is not FieldReference field) continue;

                var load = instructions[i - 2];
                var value = instructions[i - 1];
                bool isValueType;
                try
                {
                    isValueType = field.FieldType.IsValueType || field.FieldType.Resolve()?.IsValueType == true;
                }
                catch
                {
                    isValueType = false;
                }

                bool isZero = value.OpCode == OpCodes.Ldc_I4_0 ||
                    (value.OpCode == OpCodes.Ldc_I4 && Convert.ToInt32(value.Operand) == 0);
                if (load.OpCode == OpCodes.Ldarg_0 && isZero && isValueType)
                {
                    value.OpCode = OpCodes.Ldflda;
                    value.Operand = field;
                    store.OpCode = OpCodes.Initobj;
                    store.Operand = field.FieldType;
                    changed++;
                    continue;
                }

                if (load.OpCode == OpCodes.Ldarg_0 && value.OpCode == OpCodes.Ldc_I8 &&
                    field.FieldType.FullName == "System.Int32" && Convert.ToInt64(value.Operand) == 0xFFFFFFFFL)
                {
                    value.OpCode = OpCodes.Ldc_I4_M1;
                    value.Operand = null;
                    changed++;
                }
            }
            Console.WriteLine($"fixed {changed} reset instruction(s) in {method.DeclaringType.FullName}::{method.Name}");
        }

        WriteAssembly(assembly, path, path);
    }

    private static int ParseOffset(string value)
    {
        value = value.Trim();
        if (value.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) value = value.Substring(2);
        return Convert.ToInt32(value, 16);
    }

    private static void NopRange(string path, string typeName, string methodName, string startText, string endText)
    {
        int start = ParseOffset(startText);
        int end = ParseOffset(endText);
        string directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        var assembly = ReadAssembly(path, directory);
        var matches = AllTypes(assembly.MainModule)
            .Where(t => t.FullName == typeName || t.FullName.EndsWith("." + typeName, StringComparison.Ordinal))
            .SelectMany(t => t.Methods.Where(m => m.Name == methodName))
            .ToList();
        if (matches.Count == 0)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("method not found");
        }

        int changed = 0;
        foreach (var method in matches)
        {
            if (!method.HasBody) continue;
            foreach (var instruction in method.Body.Instructions)
            {
                if (instruction.Offset < start || instruction.Offset >= end) continue;
                instruction.OpCode = OpCodes.Nop;
                instruction.Operand = null;
                changed++;
            }
            Console.WriteLine($"nop {changed} instruction(s) in {method.DeclaringType.FullName}::{method.Name} [{startText},{endText})");
        }

        WriteAssembly(assembly, path, path);
    }

    private static void FixSingleton(string path, string typeName)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        var assembly = ReadAssembly(path, directory);
        var type = AllTypes(assembly.MainModule)
            .FirstOrDefault(t => t.FullName == typeName || t.FullName.EndsWith("." + typeName, StringComparison.Ordinal));
        if (type == null)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("type not found: " + typeName);
        }

        var field = type.Fields.FirstOrDefault(f => f.IsStatic && f.FieldType.FullName == type.FullName && f.Name.Contains("Instance", StringComparison.Ordinal))
                    ?? type.Fields.FirstOrDefault(f => f.IsStatic && f.FieldType.FullName == type.FullName);
        if (field == null)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("static instance field not found on " + type.FullName);
        }

        var ctor = type.Methods.FirstOrDefault(m => m.IsConstructor && !m.IsStatic && m.Parameters.Count == 0);
        if (ctor == null)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("parameterless constructor not found on " + type.FullName);
        }

        var getter = type.Methods.FirstOrDefault(m => m.IsStatic && m.Name == "get_Instance" && m.Parameters.Count == 0);
        if (getter == null)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("get_Instance not found on " + type.FullName);
        }

        var body = new MethodBody(getter)
        {
            MaxStackSize = 1,
            InitLocals = false,
        };
        var loadField = Instruction.Create(OpCodes.Ldsfld, field);
        var branch = Instruction.Create(OpCodes.Brtrue_S, loadField);
        var create = Instruction.Create(OpCodes.Newobj, ctor);
        var store = Instruction.Create(OpCodes.Stsfld, field);
        var returnField = Instruction.Create(OpCodes.Ldsfld, field);
        var ret = Instruction.Create(OpCodes.Ret);
        branch.Operand = returnField;
        body.Instructions.Add(loadField);
        body.Instructions.Add(branch);
        body.Instructions.Add(create);
        body.Instructions.Add(store);
        body.Instructions.Add(returnField);
        body.Instructions.Add(ret);
        getter.Body = body;
        Console.WriteLine($"singleton {type.FullName}: field={field.Name}, ctor={ctor.Name}");

        WriteAssembly(assembly, path, path);
    }

    private static void RetargetConstructor(string path, string callerTypeName, string callerMethodName, string targetTypeName)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        var assembly = ReadAssembly(path, directory);
        var targetType = AllTypes(assembly.MainModule)
            .FirstOrDefault(t => t.FullName == targetTypeName || t.FullName.EndsWith("." + targetTypeName, StringComparison.Ordinal));
        if (targetType == null)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("target type not found: " + targetTypeName);
        }

        var targetCtor = targetType.Methods.FirstOrDefault(m => m.IsConstructor && m.Parameters.Count == 0);
        if (targetCtor == null)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("parameterless constructor not found on " + targetType.FullName);
        }

        var callers = AllTypes(assembly.MainModule)
            .Where(t => t.FullName == callerTypeName || t.FullName.EndsWith("." + callerTypeName, StringComparison.Ordinal))
            .SelectMany(t => t.Methods.Where(m => m.Name == callerMethodName))
            .ToList();
        if (callers.Count == 0)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("caller method not found");
        }

        int changed = 0;
        foreach (var caller in callers)
        {
            if (!caller.HasBody) continue;
            foreach (var instruction in caller.Body.Instructions)
            {
                if (instruction.OpCode != OpCodes.Newobj) continue;
                if (instruction.Operand is not MethodReference ctor) continue;
                if (!ctor.DeclaringType.FullName.Contains("RGameConfigTomlLoaderBase", StringComparison.Ordinal)) continue;
                instruction.Operand = targetCtor;
                changed++;
            }
            Console.WriteLine($"retargeted {changed} constructor(s) in {caller.DeclaringType.FullName}::{caller.Name} -> {targetType.FullName}");
        }

        WriteAssembly(assembly, path, path);
    }

    private static void StubMethod(string path, string typeName, string methodName)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        var assembly = ReadAssembly(path, directory);
        var matches = AllTypes(assembly.MainModule)
            .Where(t => t.FullName == typeName || t.FullName.EndsWith("." + typeName, StringComparison.Ordinal))
            .SelectMany(t => t.Methods.Where(m => m.Name == methodName))
            .ToList();
        if (matches.Count == 0)
        {
            DisposeAssembly(assembly);
            throw new InvalidOperationException("method not found");
        }

        foreach (var method in matches)
        {
            var body = new MethodBody(method)
            {
                MaxStackSize = 0,
                InitLocals = false,
            };
            body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            method.Body = body;
            Console.WriteLine($"stubbed {method.DeclaringType.FullName}::{method.Name}");
        }

        WriteAssembly(assembly, path, path);
    }

    private static void Dump(string path, string typeName, string methodName)
    {
        using var asm = AssemblyDefinition.ReadAssembly(path);
        var matches = AllTypes(asm.MainModule)
            .Where(t => t.FullName == typeName || t.FullName.EndsWith("." + typeName, StringComparison.Ordinal))
            .SelectMany(t => t.Methods.Where(m => m.Name == methodName).Select(m => (Type: t, Method: m)))
            .ToList();
        if (matches.Count == 0)
        {
            Console.Error.WriteLine("method not found");
            return;
        }
        foreach (var (type, method) in matches)
        {
            Console.WriteLine("===== " + type.FullName + "::" + method.Name);
            Console.WriteLine("attributes: " + method.Attributes + " return: " + method.ReturnType);
            if (!method.HasBody) { Console.WriteLine("NO BODY"); continue; }
            Console.WriteLine("maxstack: " + method.Body.MaxStackSize + " initlocals: " + method.Body.InitLocals);
            for (int i = 0; i < method.Body.Variables.Count; i++)
                Console.WriteLine("  local " + i + ": " + method.Body.Variables[i].VariableType);
            foreach (var instruction in method.Body.Instructions)
                Console.WriteLine($"  IL_{instruction.Offset:X4}: {instruction.OpCode,-12} {instruction.Operand}");
            foreach (var handler in method.Body.ExceptionHandlers)
                Console.WriteLine($"  EH {handler.HandlerType} try {handler.TryStart?.Offset:X4}-{handler.TryEnd?.Offset:X4} handler {handler.HandlerStart?.Offset:X4}-{handler.HandlerEnd?.Offset:X4} catch {handler.CatchType}");
        }
    }
}
