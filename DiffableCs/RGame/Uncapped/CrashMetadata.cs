namespace Uncapped;

[IsReadOnly]
public struct CrashMetadata
{
	public readonly string Section; //Field offset: 0x0
	public readonly Dictionary<String, Object> Metadata; //Field offset: 0x8
	public readonly bool ShouldInclude; //Field offset: 0x10

	public CrashMetadata(string section, Dictionary<String, Object> metadata, bool shouldInclude = true) { }

	public static CrashMetadata None() { }

}

