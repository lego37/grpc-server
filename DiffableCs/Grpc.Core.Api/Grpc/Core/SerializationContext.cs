namespace Grpc.Core;

public abstract class SerializationContext
{

	protected SerializationContext() { }

	public override void Complete(Byte[] payload) { }

	public override void Complete() { }

	public override IBufferWriter<Byte> GetBufferWriter() { }

	public override void SetPayloadLength(int payloadLength) { }

}

