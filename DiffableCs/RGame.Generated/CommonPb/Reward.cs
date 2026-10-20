namespace CommonPb;

public sealed class Reward : IMessage<Reward>, IMessage, IEquatable<Reward>, IDeepCloneable<Reward>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Reward <.cctor>b__45_0() { }

	}

	internal enum RewardItemOneofCase
	{
		None = 0,
		Entitlement = 5,
		FeatureUnlock = 6,
		Stats = 7,
	}

	private static readonly MessageParser<Reward> _parser; //Field offset: 0x0
	public const int RewardTypeFieldNumber = 1; //Field offset: 0x0
	public const int EntitlementFieldNumber = 5; //Field offset: 0x0
	public const int FeatureUnlockFieldNumber = 6; //Field offset: 0x0
	public const int StatsFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private RewardType rewardType_; //Field offset: 0x18
	private object rewardItem_; //Field offset: 0x20
	private RewardItemOneofCase rewardItemCase_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RewardItemEntitlementList Entitlement
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public RewardItemFeatureUnlockList FeatureUnlock
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<Reward> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RewardItemOneofCase RewardItemCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RewardType RewardType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RewardItemStatList Stats
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static Reward() { }

	[DebuggerNonUserCode]
	public Reward() { }

	[DebuggerNonUserCode]
	public Reward(Reward other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearRewardItem() { }

	[DebuggerNonUserCode]
	public override Reward Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(Reward other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RewardItemEntitlementList get_Entitlement() { }

	public RewardItemFeatureUnlockList get_FeatureUnlock() { }

	public static MessageParser<Reward> get_Parser() { }

	public RewardItemOneofCase get_RewardItemCase() { }

	public RewardType get_RewardType() { }

	public RewardItemStatList get_Stats() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(Reward other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Entitlement(RewardItemEntitlementList value) { }

	public void set_FeatureUnlock(RewardItemFeatureUnlockList value) { }

	public void set_RewardType(RewardType value) { }

	public void set_Stats(RewardItemStatList value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

