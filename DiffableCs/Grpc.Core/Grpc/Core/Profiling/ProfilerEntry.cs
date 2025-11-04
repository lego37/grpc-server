namespace Grpc.Core.Profiling;

internal struct ProfilerEntry
{
	internal enum Type
	{
		BEGIN = 0,
		END = 1,
		MARK = 2,
	}

	public Timespec timespec; //Field offset: 0x0
	public Type type; //Field offset: 0x10
	public string tag; //Field offset: 0x18

	public ProfilerEntry(Timespec timespec, Type type, string tag) { }

	internal static string GetTypeAbbreviation(Type type) { }

	public virtual string ToString() { }

}

