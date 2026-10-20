namespace Steamworks.Data;

public struct OutgoingPacket
{
	[CompilerGenerated]
	private uint <Address>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ushort <Port>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private Byte[] <Data>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private int <Size>k__BackingField; //Field offset: 0x10

	public internal uint Address
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		internal set { } //Length: 3
	}

	public internal Byte[] Data
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public internal ushort Port
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	public internal int Size
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 112
		[CompilerGenerated]
		internal set { } //Length: 876
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_Address() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Byte[] get_Data() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ushort get_Port() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Size() { }

	[CompilerGenerated]
	internal void set_Address(uint value) { }

	[CompilerGenerated]
	internal void set_Data(Byte[] value) { }

	[CompilerGenerated]
	internal void set_Port(ushort value) { }

	[CompilerGenerated]
	internal void set_Size(int value) { }

}

