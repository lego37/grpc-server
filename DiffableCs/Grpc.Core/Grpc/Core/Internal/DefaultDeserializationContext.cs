namespace Grpc.Core.Internal;

internal class DefaultDeserializationContext : DeserializationContext
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DefaultDeserializationContext <.cctor>b__12_0() { }

	}

	private static readonly ThreadLocal<DefaultDeserializationContext> threadLocalInstance; //Field offset: 0x0
	private IBufferReader bufferReader; //Field offset: 0x10
	private int payloadLength; //Field offset: 0x18
	private ReusableSliceBuffer cachedSliceBuffer; //Field offset: 0x20

	public virtual int PayloadLength
	{
		 get { } //Length: 4
	}

	private static DefaultDeserializationContext() { }

	public DefaultDeserializationContext() { }

	public virtual int get_PayloadLength() { }

	public static DefaultDeserializationContext GetInitializedThreadLocal(IBufferReader bufferReader) { }

	public void Initialize(IBufferReader bufferReader) { }

	public virtual Byte[] PayloadAsNewBuffer() { }

	public virtual ReadOnlySequence<Byte> PayloadAsReadOnlySequence() { }

	public void Reset() { }

}

