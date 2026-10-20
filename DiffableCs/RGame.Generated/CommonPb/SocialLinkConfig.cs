namespace CommonPb;

public sealed class SocialLinkConfig : IMessage<SocialLinkConfig>, IMessage, IEquatable<SocialLinkConfig>, IDeepCloneable<SocialLinkConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SocialLinkConfig <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<SocialLinkConfig> _parser; //Field offset: 0x0
	public const int RewardConfigFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SocialLinkRewardConfig rewardConfig_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SocialLinkConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SocialLinkRewardConfig RewardConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SocialLinkConfig() { }

	[DebuggerNonUserCode]
	public SocialLinkConfig() { }

	[DebuggerNonUserCode]
	public SocialLinkConfig(SocialLinkConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SocialLinkConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(SocialLinkConfig other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SocialLinkConfig> get_Parser() { }

	public SocialLinkRewardConfig get_RewardConfig() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SocialLinkConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_RewardConfig(SocialLinkRewardConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

