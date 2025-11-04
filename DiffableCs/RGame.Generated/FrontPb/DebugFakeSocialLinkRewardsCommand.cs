namespace FrontPb;

public sealed class DebugFakeSocialLinkRewardsCommand : IMessage<DebugFakeSocialLinkRewardsCommand>, IMessage, IEquatable<DebugFakeSocialLinkRewardsCommand>, IDeepCloneable<DebugFakeSocialLinkRewardsCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugFakeSocialLinkRewardsCommand <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DebugFakeSocialLinkRewardsCommand> _parser; //Field offset: 0x0
	public const int SocialLinkTypeFieldNumber = 1; //Field offset: 0x0
	public const int SocialLinkRewardIdsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_socialLinkRewardIds_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SocialLinkTypeFlag socialLinkType_; //Field offset: 0x18
	private readonly RepeatedField<UInt32> socialLinkRewardIds_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugFakeSocialLinkRewardsCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> SocialLinkRewardIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public SocialLinkTypeFlag SocialLinkType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static DebugFakeSocialLinkRewardsCommand() { }

	[DebuggerNonUserCode]
	public DebugFakeSocialLinkRewardsCommand() { }

	[DebuggerNonUserCode]
	public DebugFakeSocialLinkRewardsCommand(DebugFakeSocialLinkRewardsCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugFakeSocialLinkRewardsCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugFakeSocialLinkRewardsCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugFakeSocialLinkRewardsCommand> get_Parser() { }

	public RepeatedField<UInt32> get_SocialLinkRewardIds() { }

	public SocialLinkTypeFlag get_SocialLinkType() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugFakeSocialLinkRewardsCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SocialLinkType(SocialLinkTypeFlag value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

