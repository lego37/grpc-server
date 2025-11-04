namespace Grpc.Core.Profiling;

internal interface IProfiler
{

	public void Begin(string tag) { }

	public void End(string tag) { }

	public void Mark(string tag) { }

}

