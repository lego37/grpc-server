namespace BugsnagUnity;

internal class PerformanceHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Assembly, Type> <>9__6_0; //Field offset: 0x8
		public static Func<Type, Boolean> <>9__6_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Type <InitializeGetCurrentContextInternalMethodIfNeeded>b__6_0(Assembly assembly) { }

		internal bool <InitializeGetCurrentContextInternalMethodIfNeeded>b__6_1(Type type) { }

	}

	private class PerformanceState
	{
		public string currentContextSpanId; //Field offset: 0x10
		public string currentContextTraceId; //Field offset: 0x18

		public PerformanceState(string currentContextSpanId, string currentContextTraceId) { }

	}

	private const string BUGSNAG_PERFORMANCE_ASSEMBLY_NAME = "BugsnagUnityPerformance.BugsnagPerformance"; //Field offset: 0x0
	private const string GET_PERFORMANCE_STATE_METHOD_NAME = "GetPerformanceState"; //Field offset: 0x0
	private static MethodInfo _getPerformanceStateMethodInfo; //Field offset: 0x0
	private static bool _isPerformanceLibraryAvailable; //Field offset: 0x8

	private static PerformanceHelper() { }

	public PerformanceHelper() { }

	internal static Correlation GetCurrentPerformanceSpanContext() { }

	private static void InitializeGetCurrentContextInternalMethodIfNeeded() { }

	private static void Log(string message) { }

}

