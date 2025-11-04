namespace FlatBuffers;

public struct Table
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

	public ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public static bool __has_identifier(ByteBuffer bb, string ident) { }

	public static int __indirect(int offset, ByteBuffer bb) { }

	public int __indirect(int offset) { }

	public int __offset(int vtableOffset) { }

	public static int __offset(int vtableOffset, int offset, ByteBuffer bb) { }

	public string __string(int offset) { }

	public T __union(int offset) { }

	public int __vector(int offset) { }

	public T[] __vector_as_array(int offset) { }

	public Span<T> __vector_as_span(int offset, int elementSize) { }

	public int __vector_len(int offset) { }

	public Table(int _i, ByteBuffer _bb) { }

	public static int CompareStrings(int offset_1, Byte[] key, ByteBuffer bb) { }

	public static int CompareStrings(int offset_1, int offset_2, ByteBuffer bb) { }

	[CompilerGenerated]
	[IsReadOnly]
	public ByteBuffer get_bb() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_bb_pos() { }

	public ByteBuffer get_ByteBuffer() { }

	[CompilerGenerated]
	private void set_bb(ByteBuffer value) { }

	[CompilerGenerated]
	private void set_bb_pos(int value) { }

}

