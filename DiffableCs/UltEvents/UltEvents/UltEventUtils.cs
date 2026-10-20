namespace UltEvents;

[Extension]
public static class UltEventUtils
{
	[CompilerGenerated]
	private sealed class <>c__26
	{
		public static readonly <>c__26<T> <>9; //Field offset: 0x0
		public static Comparison<T> <>9__26_0; //Field offset: 0x0

		private static <>c__26`1() { }

		public <>c__26`1() { }

		internal int <StableInsertionSort>b__26_0(T a, T b) { }

	}

	public const string ComponentMenuPrefix = "UltEvents/"; //Field offset: 0x0
	public const string DocumentationURL = "https://kybernetik.com.au/ultevents"; //Field offset: 0x0
	public const string APIDocumentationURL = "https://kybernetik.com.au/ultevents/api/UltEvents"; //Field offset: 0x0
	private static readonly Dictionary<Type, String> TypeNames; //Field offset: 0x0
	public const BindingFlags AnyAccessBindings = 60; //Field offset: 0x0
	public const BindingFlags InstanceBindings = 52; //Field offset: 0x0
	public const BindingFlags StaticBindings = 56; //Field offset: 0x0
	private static readonly Dictionary<Type, String> FullTypeNames; //Field offset: 0x8

	private static UltEventUtils() { }

	public static void AppendDeepToString(StringBuilder text, IEnumerator enumerator, string separator) { }

	public static int AppendNameAndGenericArguments(StringBuilder text, Type type, bool fullName = true, int skipGenericArguments = 0) { }

	[Extension]
	public static StringBuilder AppendNameCS(StringBuilder text, MemberInfo member, bool fullName = true) { }

	public static int CalculateLevenshteinDistance(string a, string b) { }

	[Extension]
	public static string DeepToString(IEnumerator enumerator) { }

	[Extension]
	public static string DeepToString(IEnumerator enumerator, string separator) { }

	[Extension]
	public static string DeepToString(IEnumerable collection, string separator) { }

	[Extension]
	public static string DeepToString(IEnumerable collection) { }

	public static string GetFullyQualifiedName(MethodBase method) { }

	[Extension]
	public static string GetNameCS(Type type, bool fullName = true) { }

	[Extension]
	public static string GetNameCS(MemberInfo member, bool fullName = true) { }

	public static string GetPlacementName(int index) { }

	[Extension]
	public static Type GetReturnType(MethodBase method) { }

	[Extension]
	public static void InvokeX(UltEvent<T0, T1, T2, T3> e, T0 parameter0, T1 parameter1, T2 parameter2, T3 parameter3) { }

	[Extension]
	public static void InvokeX(UltEvent<T0, T1, T2> e, T0 parameter0, T1 parameter1, T2 parameter2) { }

	[Extension]
	public static void InvokeX(UltEvent<T0, T1> e, T0 parameter0, T1 parameter1) { }

	[Extension]
	public static void InvokeX(UltEvent<T0> e, T0 parameter0) { }

	[Extension]
	public static void InvokeX(UltEvent e) { }

	public static void StableInsertionSort(IList<T> list, Comparison<T> comparison) { }

	public static void StableInsertionSort(IList<T> list) { }

}

