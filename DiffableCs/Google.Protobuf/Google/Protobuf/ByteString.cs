namespace Google.Protobuf;

[DefaultMember("Item")]
public sealed class ByteString : IEnumerable<Byte>, IEnumerable, IEquatable<ByteString>
{
	private static readonly ByteString empty; //Field offset: 0x0
	private readonly ReadOnlyMemory<Byte> bytes; //Field offset: 0x10

	public static ByteString Empty
	{
		 get { } //Length: 83
	}

	public bool IsEmpty
	{
		 get { } //Length: 58
	}

	public byte Item
	{
		 get { } //Length: 101
	}

	public int Length
	{
		 get { } //Length: 55
	}

	public ReadOnlyMemory<Byte> Memory
	{
		 get { } //Length: 11
	}

	public ReadOnlySpan<Byte> Span
	{
		 get { } //Length: 92
	}

	private static ByteString() { }

	private ByteString(ReadOnlyMemory<Byte> bytes) { }

	internal static ByteString AttachBytes(ReadOnlyMemory<Byte> bytes) { }

	internal static ByteString AttachBytes(Byte[] bytes) { }

	public static ByteString CopyFrom(ReadOnlySpan<Byte> bytes) { }

	public static ByteString CopyFrom(string text, Encoding encoding) { }

	public static ByteString CopyFrom(Byte[] bytes, int offset, int count) { }

	public static ByteString CopyFrom(Byte[] bytes) { }

	public static ByteString CopyFromUtf8(string text) { }

	public void CopyTo(Byte[] array, int position) { }

	public CodedInputStream CreateCodedInput() { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(ByteString other) { }

	public static ByteString FromBase64(string bytes) { }

	public static ByteString FromStream(Stream stream) { }

	public static Task<ByteString> FromStreamAsync(Stream stream, CancellationToken cancellationToken = null) { }

	public static ByteString get_Empty() { }

	public bool get_IsEmpty() { }

	public byte get_Item(int index) { }

	public int get_Length() { }

	public ReadOnlyMemory<Byte> get_Memory() { }

	public ReadOnlySpan<Byte> get_Span() { }

	public override IEnumerator<Byte> GetEnumerator() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ByteString lhs, ByteString rhs) { }

	public static bool op_Inequality(ByteString lhs, ByteString rhs) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public string ToBase64() { }

	public Byte[] ToByteArray() { }

	public string ToString(Encoding encoding) { }

	public string ToStringUtf8() { }

	public void WriteTo(Stream outputStream) { }

}

