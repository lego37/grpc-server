namespace FlatBuffers;

public struct Struct
{
	[CompilerGenerated]
	private int <bb_pos>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ByteBuffer <bb>k__BackingField; //Field offset: 0x8

	public private ByteBuffer bb
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private int bb_pos
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		private set { } //Length: 3
	}

	public Struct(int _i, ByteBuffer _bb) { }

	[CompilerGenerated]
	[IsReadOnly]
	public ByteBuffer get_bb() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_bb_pos() { }

	[CompilerGenerated]
	private void set_bb(ByteBuffer value) { }

	[CompilerGenerated]
	private void set_bb_pos(int value) { }

}

