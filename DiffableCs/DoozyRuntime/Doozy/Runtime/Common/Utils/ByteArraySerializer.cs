namespace Doozy.Runtime.Common.Utils;

[Extension]
public static class ByteArraySerializer
{

	[Extension]
	public static T Deserialize(Byte[] byteArray) { }

	[Extension]
	public static Byte[] Serialize(T data) { }

}

