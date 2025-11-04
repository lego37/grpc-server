namespace Grpc.Core;

public static class Marshallers
{

	public static Marshaller<String> StringMarshaller
	{
		 get { } //Length: 271
	}

	public static Marshaller<T> Create(Func<T, Byte[]> serializer, Func<Byte[], T> deserializer) { }

	public static Marshaller<T> Create(Action<T, SerializationContext> serializer, Func<DeserializationContext, T> deserializer) { }

	public static Marshaller<String> get_StringMarshaller() { }

}

