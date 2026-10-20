namespace GamePb;

public sealed class ResourceCost : IMessage<ResourceCost>, IMessage, IEquatable<ResourceCost>, IDeepCloneable<ResourceCost>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ResourceCost <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ResourceCost> _parser; //Field offset: 0x0
	public const int HealthPercentFieldNumber = 1; //Field offset: 0x0
	public const int PrimaryResourceFieldNumber = 2; //Field offset: 0x0
	public const int SecondaryResourceFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long healthPercent_; //Field offset: 0x18
	private long primaryResource_; //Field offset: 0x20
	private long secondaryResource_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public long HealthPercent
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ResourceCost> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public long PrimaryResource
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long SecondaryResource
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static ResourceCost() { }

	[DebuggerNonUserCode]
	public ResourceCost() { }

	[DebuggerNonUserCode]
	public ResourceCost(ResourceCost other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ResourceCost Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ResourceCost other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_HealthPercent() { }

	public static MessageParser<ResourceCost> get_Parser() { }

	public long get_PrimaryResource() { }

	public long get_SecondaryResource() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ResourceCost other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_HealthPercent(long value) { }

	public void set_PrimaryResource(long value) { }

	public void set_SecondaryResource(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

