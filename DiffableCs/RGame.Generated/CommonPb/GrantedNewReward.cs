namespace CommonPb;

public sealed class GrantedNewReward : IMessage<GrantedNewReward>, IMessage, IEquatable<GrantedNewReward>, IDeepCloneable<GrantedNewReward>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GrantedNewReward <.cctor>b__48_0() { }

	}

	internal enum RewardOneofCase
	{
		None = 0,
		ProgressionReward = 10,
		GamePlayedReward = 11,
		QuestReward = 12,
		DailyLoginReward = 13,
		SocialLinkReward = 14,
	}

	private static readonly MessageParser<GrantedNewReward> _parser; //Field offset: 0x0
	public const int ProgressionRewardFieldNumber = 10; //Field offset: 0x0
	public const int GamePlayedRewardFieldNumber = 11; //Field offset: 0x0
	public const int QuestRewardFieldNumber = 12; //Field offset: 0x0
	public const int DailyLoginRewardFieldNumber = 13; //Field offset: 0x0
	public const int SocialLinkRewardFieldNumber = 14; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object reward_; //Field offset: 0x18
	private RewardOneofCase rewardCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public DailyLoginReward DailyLoginReward
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public EndOfGameGamePlayedReward GamePlayedReward
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<GrantedNewReward> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public EndOfGameProgressionReward ProgressionReward
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public EndOfGameQuestReward QuestReward
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public RewardOneofCase RewardCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public SocialLinkReward SocialLinkReward
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static GrantedNewReward() { }

	[DebuggerNonUserCode]
	public GrantedNewReward() { }

	[DebuggerNonUserCode]
	public GrantedNewReward(GrantedNewReward other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearReward() { }

	[DebuggerNonUserCode]
	public override GrantedNewReward Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GrantedNewReward other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public DailyLoginReward get_DailyLoginReward() { }

	public static MessageDescriptor get_Descriptor() { }

	public EndOfGameGamePlayedReward get_GamePlayedReward() { }

	public static MessageParser<GrantedNewReward> get_Parser() { }

	public EndOfGameProgressionReward get_ProgressionReward() { }

	public EndOfGameQuestReward get_QuestReward() { }

	public RewardOneofCase get_RewardCase() { }

	public SocialLinkReward get_SocialLinkReward() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GrantedNewReward other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DailyLoginReward(DailyLoginReward value) { }

	public void set_GamePlayedReward(EndOfGameGamePlayedReward value) { }

	public void set_ProgressionReward(EndOfGameProgressionReward value) { }

	public void set_QuestReward(EndOfGameQuestReward value) { }

	public void set_SocialLinkReward(SocialLinkReward value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

