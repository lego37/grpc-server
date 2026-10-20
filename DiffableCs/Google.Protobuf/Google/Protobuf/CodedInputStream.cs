namespace Google.Protobuf;

public sealed class CodedInputStream : IDisposable
{
	internal const int DefaultRecursionLimit = 100; //Field offset: 0x0
	internal const int DefaultSizeLimit = 2147483647; //Field offset: 0x0
	internal const int BufferSize = 4096; //Field offset: 0x0
	private readonly bool leaveOpen; //Field offset: 0x10
	private readonly Byte[] buffer; //Field offset: 0x18
	private readonly Stream input; //Field offset: 0x20
	private ParserInternalState state; //Field offset: 0x28

	internal bool DiscardUnknownFields
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal ExtensionRegistry ExtensionRegistry
	{
		internal get { } //Length: 8
		internal set { } //Length: 82
	}

	internal Byte[] InternalBuffer
	{
		internal get { } //Length: 5
	}

	internal Stream InternalInputStream
	{
		internal get { } //Length: 5
	}

	internal ParserInternalState InternalState
	{
		internal get { } //Length: 5
	}

	public bool IsAtEnd
	{
		 get { } //Length: 151
	}

	internal uint LastTag
	{
		internal get { } //Length: 7
	}

	public long Position
	{
		 get { } //Length: 68
	}

	internal bool ReachedLimit
	{
		internal get { } //Length: 26
	}

	public int RecursionLimit
	{
		 get { } //Length: 7
	}

	public int SizeLimit
	{
		 get { } //Length: 7
	}

	public CodedInputStream(Byte[] buffer) { }

	public CodedInputStream(Byte[] buffer, int offset, int length) { }

	public CodedInputStream(Stream input) { }

	public CodedInputStream(Stream input, bool leaveOpen) { }

	internal CodedInputStream(Stream input, Byte[] buffer, int bufferPos, int bufferSize, bool leaveOpen) { }

	internal CodedInputStream(Stream input, Byte[] buffer, int bufferPos, int bufferSize, int sizeLimit, int recursionLimit, bool leaveOpen) { }

	internal void CheckReadEndOfStreamTag() { }

	public static CodedInputStream CreateWithLimits(Stream input, int sizeLimit, int recursionLimit) { }

	public override void Dispose() { }

	internal bool get_DiscardUnknownFields() { }

	internal ExtensionRegistry get_ExtensionRegistry() { }

	internal Byte[] get_InternalBuffer() { }

	internal Stream get_InternalInputStream() { }

	internal ParserInternalState get_InternalState() { }

	public bool get_IsAtEnd() { }

	internal uint get_LastTag() { }

	public long get_Position() { }

	internal bool get_ReachedLimit() { }

	public int get_RecursionLimit() { }

	public int get_SizeLimit() { }

	public bool MaybeConsumeTag(uint tag) { }

	public uint PeekTag() { }

	internal void PopLimit(int oldLimit) { }

	internal int PushLimit(int byteLimit) { }

	public bool ReadBool() { }

	public ByteString ReadBytes() { }

	public double ReadDouble() { }

	public int ReadEnum() { }

	public uint ReadFixed32() { }

	public ulong ReadFixed64() { }

	public float ReadFloat() { }

	public void ReadGroup(IMessage builder) { }

	public int ReadInt32() { }

	public long ReadInt64() { }

	public int ReadLength() { }

	public void ReadMessage(IMessage builder) { }

	internal Byte[] ReadRawBytes(int size) { }

	internal uint ReadRawLittleEndian32() { }

	internal ulong ReadRawLittleEndian64() { }

	public void ReadRawMessage(IMessage message) { }

	internal static uint ReadRawVarint32(Stream input) { }

	internal uint ReadRawVarint32() { }

	internal ulong ReadRawVarint64() { }

	public int ReadSFixed32() { }

	public long ReadSFixed64() { }

	public int ReadSInt32() { }

	public long ReadSInt64() { }

	public string ReadString() { }

	public uint ReadTag() { }

	public uint ReadUInt32() { }

	public ulong ReadUInt64() { }

	private bool RefillBuffer(bool mustSucceed) { }

	internal void set_DiscardUnknownFields(bool value) { }

	internal void set_ExtensionRegistry(ExtensionRegistry value) { }

	internal void SkipGroup(uint startGroupTag) { }

	public void SkipLastField() { }

}

