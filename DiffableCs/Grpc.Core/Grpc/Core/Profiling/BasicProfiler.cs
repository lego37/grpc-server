namespace Grpc.Core.Profiling;

internal class BasicProfiler : IProfiler
{
	private ProfilerEntry[] entries; //Field offset: 0x10
	private int count; //Field offset: 0x18

	public BasicProfiler() { }

	public BasicProfiler(int capacity) { }

	private void AddEntry(ProfilerEntry entry) { }

	public override void Begin(string tag) { }

	public void Dump(string filepath) { }

	public void Dump(TextWriter stream) { }

	public override void End(string tag) { }

	public override void Mark(string tag) { }

	public void Reset() { }

}

