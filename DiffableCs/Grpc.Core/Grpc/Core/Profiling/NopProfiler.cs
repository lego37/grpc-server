namespace Grpc.Core.Profiling;

internal class NopProfiler : IProfiler
{

	public NopProfiler() { }

	public override void Begin(string tag) { }

	public override void End(string tag) { }

	public override void Mark(string tag) { }

}

