namespace CommonPb;

public sealed class SocialLinkRewardItemState : IMessage<SocialLinkRewardItemState>, IMessage, IEquatable<SocialLinkRewardItemState>, IDeepCloneable<SocialLinkRewardItemState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SocialLinkRewardItemState <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<SocialLinkRewardItemState> _parser; //Field offset: 0x0
	public const int SocialLinkTypeFieldNumber = 1; //Field offset: 0x0
	public const int SocialLinkDropIdFieldNumber = 2; //Field offset: 0x0
	public const int IdFieldNumber = 3; //Field offset: 0x0
	public const int StateFieldNumber = 4; //Field offset: 0x0
	public const int GrantedRewardFieldNumber = 5; //Field offset: 0x0
	public const int SteamRequestIdFieldNumber = 6; //Field offset: 0x0
	public const int UnixTimeSecondsFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SocialLinkTypeFlag socialLinkType_; //Field offset: 0x18
	private string socialLinkDropId_; //Field offset: 0x20
	private uint id_; //Field offset: 0x28
	private RewardState state_; //Field offset: 0x2C
	private Reward grantedReward_; //Field offset: 0x30
	private ulong steamRequestId_; //Field offset: 0x38
	private long unixTimeSeconds_; //Field offset: 0x40

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public Reward GrantedReward
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint Id
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<SocialLinkRewardItemState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SocialLinkDropId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public SocialLinkTypeFlag SocialLinkType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RewardState State
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ulong SteamRequestId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long UnixTimeSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static SocialLinkRewardItemState() { }

	[DebuggerNonUserCode]
	public SocialLinkRewardItemState() { }

	[DebuggerNonUserCode]
	public SocialLinkRewardItemState(SocialLinkRewardItemState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SocialLinkRewardItemState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SocialLinkRewardItemState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public Reward get_GrantedReward() { }

	public uint get_Id() { }

	public static MessageParser<SocialLinkRewardItemState> get_Parser() { }

	public string get_SocialLinkDropId() { }

	public SocialLinkTypeFlag get_SocialLinkType() { }

	public RewardState get_State() { }

	public ulong get_SteamRequestId() { }

	public long get_UnixTimeSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SocialLinkRewardItemState other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GrantedReward(Reward value) { }

	public void set_Id(uint value) { }

	public void set_SocialLinkDropId(string value) { }

	public void set_SocialLinkType(SocialLinkTypeFlag value) { }

	public void set_State(RewardState value) { }

	public void set_SteamRequestId(ulong value) { }

	public void set_UnixTimeSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

