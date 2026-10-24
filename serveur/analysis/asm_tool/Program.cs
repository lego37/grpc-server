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
            Console.Error.WriteLine("usage: asm_tool inventory <dir-or-dll> [out.tsv] | dump <dll> <full-type-name> <method-name> | refs <dll>");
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
    };

    private static readonly HashSet<string> MethodsToExpose = new(StringComparer.Ordinal)
    {
        "Vuplex.WebView.Internal.WebPluginFactory::_addPlugin",
        "System.Collections.Generic.HashSet`1::AddIfNotPresent",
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
            if (IsFrameworkAssembly(name) && !isUnityCore && !isMscorlib && !isSystemAssembly)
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
                    if (isUnityCore || isMscorlib || isSystemAssembly)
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
        _ => throw new ArgumentException("unsupported type: " + typeName),
    };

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
