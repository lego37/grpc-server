namespace Google.Protobuf;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct WriteContext
{
	internal Span<Byte> buffer; //Field offset: 0x0
	internal WriterInternalState state; //Field offset: 0x10

	internal void CheckNoSpaceLeft() { }

	internal void CopyStateTo(CodedOutputStream output) { }

	internal void Flush() { }

	internal static void Initialize(ref Span<Byte>& buffer, ref WriterInternalState state, out WriteContext ctx) { }

	internal static void Initialize(CodedOutputStream output, out WriteContext ctx) { }

	internal static void Initialize(IBufferWriter<Byte> output, out WriteContext ctx) { }

	internal static void Initialize(ref Span<Byte>& buffer, out WriteContext ctx) { }

	internal void LoadStateFrom(CodedOutputStream output) { }

	public void WriteBool(bool value) { }

	public void WriteBytes(ByteString value) { }

	public void WriteDouble(double value) { }

	public void WriteEnum(int value) { }

	public void WriteFixed32(uint value) { }

	public void WriteFixed64(ulong value) { }

	public void WriteFloat(float value) { }

	public void WriteGroup(IMessage value) { }

	public void WriteInt32(int value) { }

	public void WriteInt64(long value) { }

	public void WriteLength(int length) { }

	public void WriteMessage(IMessage value) { }

	public void WriteRawTag(byte b1) { }

	public void WriteRawTag(byte b1, byte b2, byte b3, byte b4, byte b5) { }

	public void WriteRawTag(byte b1, byte b2, byte b3, byte b4) { }

	public void WriteRawTag(byte b1, byte b2, byte b3) { }

	public void WriteRawTag(byte b1, byte b2) { }

	public void WriteSFixed32(int value) { }

	public void WriteSFixed64(long value) { }

	public void WriteSInt32(int value) { }

	public void WriteSInt64(long value) { }

	public void WriteString(string value) { }

	public void WriteTag(int fieldNumber, WireType type) { }

	public void WriteTag(uint tag) { }

	public void WriteUInt32(uint value) { }

	public void WriteUInt64(ulong value) { }

}

