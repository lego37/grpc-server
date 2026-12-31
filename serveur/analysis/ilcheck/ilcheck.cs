using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

internal static class IlCheck
{
    private static int s_errors;
    private static int s_checked;

    private static void Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("usage: ilcheck <managed-dir> <assembly.dll> [type-filter] [skip] [count]");
            Environment.Exit(2);
        }

        string dir = Path.GetFullPath(args[0]);
        string target = Path.Combine(dir, args[1]);
        string filter = args.Length > 2 && args[2].Length > 0 && args[2] != "-" ? args[2] : null;
        int skip = args.Length > 3 ? int.Parse(args[3]) : 0;
        int count = args.Length > 4 ? int.Parse(args[4]) : int.MaxValue;

        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        {
            string candidate = Path.Combine(dir, new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(candidate) ? Assembly.LoadFrom(candidate) : null;
        };

        Assembly asm = Assembly.LoadFrom(target);
        Type[] rawTypes;
        try
        {
            rawTypes = asm.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            rawTypes = ex.Types;
        }

        var types = new List<Type>();
        foreach (Type t in rawTypes)
        {
            if (t == null) continue;
            if (filter != null && (t.FullName == null || t.FullName.IndexOf(filter, StringComparison.Ordinal) < 0)) continue;
            types.Add(t);
        }

        int end = Math.Min(types.Count, skip + count);
        for (int index = skip; index < end; index++)
        {
            Type t = types[index];
            Console.WriteLine("TYPE " + index + " " + t.FullName);
            Console.Out.Flush();
            ScanType(t);
        }

        Console.WriteLine("types=" + types.Count + " slice=" + skip + ".." + end + " checked=" + s_checked + " errors=" + s_errors);
        Environment.Exit(s_errors == 0 ? 0 : 1);
    }

    private static void ScanType(Type t)
    {
        Type ct = t;
        if (t.IsGenericTypeDefinition)
        {
            Type[] gp = t.GetGenericArguments();
            Type[] ga = new Type[gp.Length];
            for (int i = 0; i < ga.Length; i++) ga[i] = typeof(object);
            try { ct = t.MakeGenericType(ga); }
            catch { return; }
        }

        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                                   BindingFlags.Instance | BindingFlags.Static |
                                   BindingFlags.DeclaredOnly;

        MethodBase[] methods;
        try
        {
            MethodInfo[] mi = ct.GetMethods(flags);
            ConstructorInfo[] ci = ct.GetConstructors(flags);
            methods = new MethodBase[mi.Length + ci.Length];
            Array.Copy(mi, methods, mi.Length);
            Array.Copy(ci, 0, methods, mi.Length, ci.Length);
        }
        catch
        {
            return;
        }

        foreach (MethodBase mb in methods)
        {
            if (mb.IsAbstract) continue;
            if ((mb.MethodImplementationFlags & MethodImplAttributes.InternalCall) != 0) continue;
            if ((mb.MethodImplementationFlags & MethodImplAttributes.Runtime) != 0) continue;

            MethodBase target = mb;
            MethodInfo m = mb as MethodInfo;
            if (m != null && m.IsGenericMethodDefinition)
            {
                Type[] gp = m.GetGenericArguments();
                Type[] ga = new Type[gp.Length];
                for (int i = 0; i < ga.Length; i++) ga[i] = typeof(object);
                try { target = m.MakeGenericMethod(ga); }
                catch { continue; }
            }

            try
            {
                RuntimeHelpers.PrepareMethod(target.MethodHandle);
                IntPtr fp = target.MethodHandle.GetFunctionPointer();
                if (fp == IntPtr.Zero) throw new InvalidOperationException("no code pointer");
                s_checked++;
            }
            catch (Exception ex)
            {
                s_errors++;
                Console.WriteLine("FAIL " + t.FullName + "::" + Describe(mb) + " : " + ex.GetType().Name + ": " + OneLine(ex.Message));
            }
        }
    }

    private static string Describe(MethodBase mb)
    {
        string name = mb.Name;
        try
        {
            name += "(";
            ParameterInfo[] ps = mb.GetParameters();
            for (int i = 0; i < ps.Length; i++)
            {
                if (i > 0) name += ",";
                name += ps[i].ParameterType.Name;
            }
            name += ")";
        }
        catch { }
        return name;
    }

    private static string OneLine(string s)
    {
        if (s == null) return "";
        return s.Replace("\r", " ").Replace("\n", " ");
    }
}
