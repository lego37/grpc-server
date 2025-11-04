namespace CommonPb;

public sealed class SocialLinkRewardItemConfig : IMessage<SocialLinkRewardItemConfig>, IMessage, IEquatable<SocialLinkRewardItemConfig>, IDeepCloneable<SocialLinkRewardItemConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SocialLinkRewardItemConfig <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SocialLinkRewardItemConfig> _parser; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int RewardFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint id_; //Field offset: 0x18
	private Reward reward_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint Id
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<SocialLinkRewardItemConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public Reward Reward
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SocialLinkRewardItemConfig() { }

	[DebuggerNonUserCode]
	public SocialLinkRewardItemConfig() { }

	[DebuggerNonUserCode]
	public SocialLinkRewardItemConfig(SocialLinkRewardItemConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SocialLinkRewardItemConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SocialLinkRewardItemConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_Id() { }

	public static MessageParser<SocialLinkRewardItemConfig> get_Parser() { }

	public Reward get_Reward() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SocialLinkRewardItemConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Id(uint value) { }

	public void set_Reward(Reward value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

