namespace Uncapped;

public struct PresentationLabelCacheUpdateEventArgs
{
	[CompilerGenerated]
	private readonly uint <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Byte[] <LabelBuffer>k__BackingField; //Field offset: 0x8

	public Byte[] LabelBuffer
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public uint Type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public PresentationLabelCacheUpdateEventArgs(uint type, Byte[] labelRaw) { }

	[CompilerGenerated]
	[IsReadOnly]
	public Byte[] get_LabelBuffer() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_Type() { }

}

