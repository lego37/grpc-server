namespace CommonPb;

public sealed class GamePlayedRecord : IMessage<GamePlayedRecord>, IMessage, IEquatable<GamePlayedRecord>, IDeepCloneable<GamePlayedRecord>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GamePlayedRecord <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<GamePlayedRecord> _parser; //Field offset: 0x0
	public const int UnixTimeSecondsFieldNumber = 1; //Field offset: 0x0
	public const int GameHandleFieldNumber = 2; //Field offset: 0x0
	public const int RewardFieldNumber = 3; //Field offset: 0x0
	public const int RewardStateFieldNumber = 4; //Field offset: 0x0
	public const int SteamRequestIdFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long unixTimeSeconds_; //Field offset: 0x18
	private GameHandle gameHandle_; //Field offset: 0x20
	private Reward reward_; //Field offset: 0x28
	private RewardState rewardState_; //Field offset: 0x30
	private ulong steamRequestId_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameHandle GameHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<GamePlayedRecord> Parser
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

	[DebuggerNonUserCode]
	public RewardState RewardState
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

	private static GamePlayedRecord() { }

	[DebuggerNonUserCode]
	public GamePlayedRecord() { }

	[DebuggerNonUserCode]
	public GamePlayedRecord(GamePlayedRecord other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GamePlayedRecord Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GamePlayedRecord other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameHandle get_GameHandle() { }

	public static MessageParser<GamePlayedRecord> get_Parser() { }

	public Reward get_Reward() { }

	public RewardState get_RewardState() { }

	public ulong get_SteamRequestId() { }

	public long get_UnixTimeSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GamePlayedRecord other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameHandle(GameHandle value) { }

	public void set_Reward(Reward value) { }

	public void set_RewardState(RewardState value) { }

	public void set_SteamRequestId(ulong value) { }

	public void set_UnixTimeSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

