namespace CommonPb;

public sealed class RewardItemFeatureUnlockList : IMessage<RewardItemFeatureUnlockList>, IMessage, IEquatable<RewardItemFeatureUnlockList>, IDeepCloneable<RewardItemFeatureUnlockList>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RewardItemFeatureUnlockList <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<RewardItemFeatureUnlockList> _parser; //Field offset: 0x0
	public const int ListFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<RewardItemFeatureUnlock> _repeated_list_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<RewardItemFeatureUnlock> list_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<RewardItemFeatureUnlock> List
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<RewardItemFeatureUnlockList> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static RewardItemFeatureUnlockList() { }

	[DebuggerNonUserCode]
	public RewardItemFeatureUnlockList() { }

	[DebuggerNonUserCode]
	public RewardItemFeatureUnlockList(RewardItemFeatureUnlockList other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override RewardItemFeatureUnlockList Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(RewardItemFeatureUnlockList other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<RewardItemFeatureUnlock> get_List() { }

	public static MessageParser<RewardItemFeatureUnlockList> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(RewardItemFeatureUnlockList other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

