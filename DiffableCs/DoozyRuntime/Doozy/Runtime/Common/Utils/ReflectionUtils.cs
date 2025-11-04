namespace Doozy.Runtime.Common.Utils;

[Extension]
public static class ReflectionUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TypeInfo, Boolean> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <get_doozyEditorAssembly>b__5_0(TypeInfo typeInfo) { }

	}

	[CompilerGenerated]
	private sealed class <>c__13
	{
		public static readonly <>c__13<T> <>9; //Field offset: 0x0
		public static Func<Type, Boolean> <>9__13_0; //Field offset: 0x0

		private static <>c__13`1() { }

		public <>c__13`1() { }

		internal bool <GetTypesThatImplementInterface>b__13_0(Type p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__14
	{
		public static readonly <>c__14<T> <>9; //Field offset: 0x0
		public static Func<Assembly, IEnumerable`1<Type>> <>9__14_0; //Field offset: 0x0
		public static Func<Type, Boolean> <>9__14_1; //Field offset: 0x0

		private static <>c__14`1() { }

		public <>c__14`1() { }

		internal IEnumerable<Type> <GetTypesThatImplementInterface>b__14_0(Assembly s) { }

		internal bool <GetTypesThatImplementInterface>b__14_1(Type p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__21
	{
		public static readonly <>c__21<T> <>9; //Field offset: 0x0
		public static Func<Object, Boolean> <>9__21_0; //Field offset: 0x0

		private static <>c__21`1() { }

		public <>c__21`1() { }

		internal bool <HasAttribute>b__21_0(object t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public Type to; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal bool <IsCastableTo>b__0(MethodInfo m) { }

	}

	private static Assembly[] s_domainAssemblies; //Field offset: 0x0
	private static Assembly s_doozyEditorAssembly; //Field offset: 0x8
	private static Assembly s_doozyRuntimeAssembly; //Field offset: 0x10
	private static IEnumerable<Type> s_doozyRuntimeTypes; //Field offset: 0x18

	public static IEnumerable<Assembly> domainAssemblies
	{
		 get { } //Length: 238
	}

	public static Assembly doozyEditorAssembly
	{
		 get { } //Length: 757
	}

	public static Assembly doozyRuntimeAssembly
	{
		 get { } //Length: 422
	}

	public static IEnumerable<Type> doozyRuntimeTypes
	{
		 get { } //Length: 649
	}

	public static IEnumerable<Assembly> get_domainAssemblies() { }

	public static Assembly get_doozyEditorAssembly() { }

	public static Assembly get_doozyRuntimeAssembly() { }

	public static IEnumerable<Type> get_doozyRuntimeTypes() { }

	private static bool GetAttribute(IEnumerable<Object> attributes, out T attributeOut) { }

	public static bool GetAttribute(Type classType, out T attributeOut) { }

	public static bool GetAttribute(Type classType, string fieldName, out T attributeOut) { }

	public static IEnumerable<T> GetAttributeReferences(IEnumerable<Type> types) { }

	public static IEnumerable<Type> GetDerivedTypes(IEnumerable<Type> types, Type baseType) { }

	public static IEnumerable<Type> GetDerivedTypes(Assembly assembly, Type baseType) { }

	public static IEnumerable<Type> GetDerivedTypes(Type baseType) { }

	public static IEnumerable<Type> GetTypesThatImplementInterface(Assembly fromAssembly) { }

	public static IEnumerable<Type> GetTypesThatImplementInterface() { }

	public static bool HasAttribute(IEnumerable<Object> attributes) { }

	[Extension]
	public static bool IsCastableTo(Type from, Type to) { }

	[Extension]
	public static string PrettyName(Type type) { }

}

