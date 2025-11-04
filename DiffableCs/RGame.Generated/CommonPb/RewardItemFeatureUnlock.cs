namespace CommonPb;

public sealed class RewardItemFeatureUnlock : IMessage<RewardItemFeatureUnlock>, IMessage, IEquatable<RewardItemFeatureUnlock>, IDeepCloneable<RewardItemFeatureUnlock>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RewardItemFeatureUnlock <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<RewardItemFeatureUnlock> _parser; //Field offset: 0x0
	public const int FeatureFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private FeatureUnlockBit feature_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public FeatureUnlockBit Feature
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<RewardItemFeatureUnlock> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static RewardItemFeatureUnlock() { }

	[DebuggerNonUserCode]
	public RewardItemFeatureUnlock() { }

	[DebuggerNonUserCode]
	public RewardItemFeatureUnlock(RewardItemFeatureUnlock other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override RewardItemFeatureUnlock Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(RewardItemFeatureUnlock other) { }

	public static MessageDescriptor get_Descriptor() { }

	public FeatureUnlockBit get_Feature() { }

	public static MessageParser<RewardItemFeatureUnlock> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(RewardItemFeatureUnlock other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Feature(FeatureUnlockBit value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

