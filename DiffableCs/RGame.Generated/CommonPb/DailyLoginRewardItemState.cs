namespace CommonPb;

public sealed class DailyLoginRewardItemState : IMessage<DailyLoginRewardItemState>, IMessage, IEquatable<DailyLoginRewardItemState>, IDeepCloneable<DailyLoginRewardItemState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DailyLoginRewardItemState <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<DailyLoginRewardItemState> _parser; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int StateFieldNumber = 2; //Field offset: 0x0
	public const int GrantedRewardFieldNumber = 3; //Field offset: 0x0
	public const int SteamRequestIdFieldNumber = 4; //Field offset: 0x0
	public const int UnixTimeSecondsFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint id_; //Field offset: 0x18
	private RewardState state_; //Field offset: 0x1C
	private Reward grantedReward_; //Field offset: 0x20
	private ulong steamRequestId_; //Field offset: 0x28
	private long unixTimeSeconds_; //Field offset: 0x30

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
	public static MessageParser<DailyLoginRewardItemState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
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

	private static DailyLoginRewardItemState() { }

	[DebuggerNonUserCode]
	public DailyLoginRewardItemState() { }

	[DebuggerNonUserCode]
	public DailyLoginRewardItemState(DailyLoginRewardItemState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DailyLoginRewardItemState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DailyLoginRewardItemState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public Reward get_GrantedReward() { }

	public uint get_Id() { }

	public static MessageParser<DailyLoginRewardItemState> get_Parser() { }

	public RewardState get_State() { }

	public ulong get_SteamRequestId() { }

	public long get_UnixTimeSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DailyLoginRewardItemState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GrantedReward(Reward value) { }

	public void set_Id(uint value) { }

	public void set_State(RewardState value) { }

	public void set_SteamRequestId(ulong value) { }

	public void set_UnixTimeSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

