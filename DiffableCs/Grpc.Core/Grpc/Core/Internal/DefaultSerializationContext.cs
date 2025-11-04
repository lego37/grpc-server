namespace Grpc.Core.Internal;

internal class DefaultSerializationContext : SerializationContext
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DefaultSerializationContext <.cctor>b__12_0() { }

	}

	internal struct UsageScope : IDisposable
	{
		private readonly DefaultSerializationContext context; //Field offset: 0x0

		public DefaultSerializationContext Context
		{
			 get { } //Length: 4
		}

		public UsageScope(DefaultSerializationContext context) { }

		public override void Dispose() { }

		public DefaultSerializationContext get_Context() { }

	}

	private static readonly ThreadLocal<DefaultSerializationContext> threadLocalInstance; //Field offset: 0x0
	private bool isComplete; //Field offset: 0x10
	private SliceBufferSafeHandle sliceBuffer; //Field offset: 0x18

	private static DefaultSerializationContext() { }

	public DefaultSerializationContext() { }

	public virtual void Complete(Byte[] payload) { }

	public virtual void Complete() { }

	public virtual IBufferWriter<Byte> GetBufferWriter() { }

	public static UsageScope GetInitializedThreadLocalScope() { }

	internal SliceBufferSafeHandle GetPayload() { }

	public void Reset() { }

	public virtual void SetPayloadLength(int payloadLength) { }

}

