namespace Grpc.Core;

public class AuthProperty
{
	private static readonly Encoding EncodingUTF8; //Field offset: 0x0
	private string name; //Field offset: 0x10
	private Byte[] valueBytes; //Field offset: 0x18
	private string lazyValue; //Field offset: 0x20

	public string Name
	{
		 get { } //Length: 5
	}

	public string Value
	{
		 get { } //Length: 228
	}

	public Byte[] ValueBytes
	{
		 get { } //Length: 131
	}

	internal Byte[] ValueBytesUnsafe
	{
		internal get { } //Length: 5
	}

	private static AuthProperty() { }

	private AuthProperty(string name, Byte[] valueBytes) { }

	public static AuthProperty Create(string name, Byte[] valueBytes) { }

	internal static AuthProperty CreateUnsafe(string name, Byte[] valueBytes) { }

	public string get_Name() { }

	public string get_Value() { }

	public Byte[] get_ValueBytes() { }

	internal Byte[] get_ValueBytesUnsafe() { }

}

