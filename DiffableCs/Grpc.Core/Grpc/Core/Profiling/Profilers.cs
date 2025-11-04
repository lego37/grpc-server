namespace Grpc.Core.Profiling;

[Extension]
internal static class Profilers
{
	private static readonly NopProfiler DefaultProfiler; //Field offset: 0x0
	private static readonly ThreadLocal<IProfiler> profilers; //Field offset: 0x8

	private static Profilers() { }

	public static IProfiler ForCurrentThread() { }

	[Extension]
	public static ProfilerScope NewScope(IProfiler profiler, string tag) { }

	public static void SetForCurrentThread(IProfiler profiler) { }

}

