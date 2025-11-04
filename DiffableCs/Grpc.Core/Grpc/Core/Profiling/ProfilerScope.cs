namespace Grpc.Core.Profiling;

internal struct ProfilerScope : IDisposable
{
	private readonly IProfiler profiler; //Field offset: 0x0
	private readonly string tag; //Field offset: 0x8

	public ProfilerScope(IProfiler profiler, string tag) { }

	public override void Dispose() { }

}

