namespace FlatBuffers;

public class ByteBuffer
{
	private static Dictionary<Type, Int32> genericSizes; //Field offset: 0x0
	public ByteBufferAllocator _buffer; //Field offset: 0x10
	private int _pos; //Field offset: 0x18

	public int Length
	{
		 get { } //Length: 26
	}

	public int Position
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static ByteBuffer() { }

	public ByteBuffer(Byte[] buffer, int pos) { }

	public ByteBuffer(ByteBufferAllocator allocator, int position) { }

	public ByteBuffer(int size) { }

	public ByteBuffer(Byte[] buffer) { }

	public static int ArraySize(T[] x) { }

	public static int ArraySize(ArraySegment<T> x) { }

	public static int ArraySize(Span<T> x) { }

	private void AssertOffsetAndLength(int offset, int length) { }

	public ByteBuffer Duplicate() { }

	public byte Get(int index) { }

	public int get_Length() { }

	public int get_Position() { }

	public double GetDouble(int offset) { }

	public float GetFloat(int offset) { }

	public int GetInt(int offset) { }

	public long GetLong(int offset) { }

	public sbyte GetSbyte(int index) { }

	public short GetShort(int offset) { }

	public string GetStringUTF8(int startPos, int len) { }

	public uint GetUint(int offset) { }

	public ulong GetUlong(int offset) { }

	public ushort GetUshort(int offset) { }

	public void GrowFront(int newSize) { }

	public static bool IsSupportedType() { }

	public int Put(int offset, Span<T> x) { }

	public int Put(int offset, T[] x) { }

	public void Put(int offset, byte value) { }

	public int Put(int offset, ArraySegment<T> x) { }

	public int Put(int offset, IntPtr ptr, int sizeInBytes) { }

	public void PutByte(int offset, byte value) { }

	public void PutByte(int offset, byte value, int count) { }

	public void PutDouble(int offset, double value) { }

	public void PutFloat(int offset, float value) { }

	public void PutInt(int offset, int value) { }

	public void PutLong(int offset, long value) { }

	public void PutSbyte(int offset, sbyte value) { }

	public void PutShort(int offset, short value) { }

	public void PutStringUTF8(int offset, string value) { }

	public void PutUint(int offset, uint value) { }

	public void PutUlong(int offset, ulong value) { }

	public void PutUshort(int offset, ushort value) { }

	protected ulong ReadLittleEndian(int offset, int count) { }

	public void Reset() { }

	public static ushort ReverseBytes(ushort input) { }

	public static ulong ReverseBytes(ulong input) { }

	public static uint ReverseBytes(uint input) { }

	public void set_Position(int value) { }

	public static int SizeOf() { }

	public T[] ToArray(int pos, int len) { }

	public Byte[] ToArray(int pos, int len) { }

	public Byte[] ToFullArray() { }

	public Memory<Byte> ToMemory(int pos, int len) { }

	public ReadOnlyMemory<Byte> ToReadOnlyMemory(int pos, int len) { }

	public Byte[] ToSizedArray() { }

	public Span<Byte> ToSpan(int pos, int len) { }

	protected void WriteLittleEndian(int offset, int count, ulong data) { }

}

