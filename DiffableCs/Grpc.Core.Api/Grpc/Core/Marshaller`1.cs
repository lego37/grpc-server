namespace Grpc.Core;

public class Marshaller
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<T, Byte[]> <>9__5_0; //Field offset: 0x0
		public static Func<Byte[], T> <>9__5_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Byte[] <.ctor>b__5_0(T msg) { }

		internal T <.ctor>b__5_1(Byte[] payload) { }

	}

	private readonly Func<T, Byte[]> serializer; //Field offset: 0x0
	private readonly Func<Byte[], T> deserializer; //Field offset: 0x0
	private readonly Action<T, SerializationContext> contextualSerializer; //Field offset: 0x0
	private readonly Func<DeserializationContext, T> contextualDeserializer; //Field offset: 0x0

	public Func<DeserializationContext, T> ContextualDeserializer
	{
		 get { } //Length: 5
	}

	public Action<T, SerializationContext> ContextualSerializer
	{
		 get { } //Length: 5
	}

	public Func<Byte[], T> Deserializer
	{
		 get { } //Length: 5
	}

	public Func<T, Byte[]> Serializer
	{
		 get { } //Length: 5
	}

	public Marshaller`1(Func<T, Byte[]> serializer, Func<Byte[], T> deserializer) { }

	public Marshaller`1(Action<T, SerializationContext> serializer, Func<DeserializationContext, T> deserializer) { }

	private T EmulateContextualDeserializer(DeserializationContext context) { }

	private void EmulateContextualSerializer(T message, SerializationContext context) { }

	public Func<DeserializationContext, T> get_ContextualDeserializer() { }

	public Action<T, SerializationContext> get_ContextualSerializer() { }

	public Func<Byte[], T> get_Deserializer() { }

	public Func<T, Byte[]> get_Serializer() { }

}

