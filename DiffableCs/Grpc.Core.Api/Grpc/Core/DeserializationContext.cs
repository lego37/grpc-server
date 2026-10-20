namespace Grpc.Core;

public abstract class DeserializationContext
{

	public abstract int PayloadLength
	{
		 get { } //Length: 0
	}

	protected DeserializationContext() { }

	public abstract int get_PayloadLength() { }

	public override Byte[] PayloadAsNewBuffer() { }

	public override ReadOnlySequence<Byte> PayloadAsReadOnlySequence() { }

}

