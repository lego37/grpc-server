namespace CommonPb;

public sealed class PlayerProgression : IMessage<PlayerProgression>, IMessage, IEquatable<PlayerProgression>, IDeepCloneable<PlayerProgression>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerProgression <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<PlayerProgression> _parser; //Field offset: 0x0
	public const int ProvingGroundsFieldNumber = 1; //Field offset: 0x0
	public const int GlobalStatSourceFieldNumber = 2; //Field offset: 0x0
	public const int CurrentSeasonFieldNumber = 3; //Field offset: 0x0
	public const int LastPlayedSeasonFieldNumber = 4; //Field offset: 0x0
	public const int DailyQuestsFieldNumber = 5; //Field offset: 0x0
	public const int DailyLoginRewardTrackFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<DailyQuestProgression> _repeated_dailyQuests_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProgressionState provingGrounds_; //Field offset: 0x18
	private StatSourceCollection globalStatSource_; //Field offset: 0x20
	private PlayerSeasonalProgression currentSeason_; //Field offset: 0x28
	private PlayerSeasonalProgression lastPlayedSeason_; //Field offset: 0x30
	private readonly RepeatedField<DailyQuestProgression> dailyQuests_; //Field offset: 0x38
	private DailyLoginRewardTrackState dailyLoginRewardTrack_; //Field offset: 0x40

	[DebuggerNonUserCode]
	public PlayerSeasonalProgression CurrentSeason
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackState DailyLoginRewardTrack
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<DailyQuestProgression> DailyQuests
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public StatSourceCollection GlobalStatSource
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public PlayerSeasonalProgression LastPlayedSeason
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerProgression> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProgressionState ProvingGrounds
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static PlayerProgression() { }

	[DebuggerNonUserCode]
	public PlayerProgression() { }

	[DebuggerNonUserCode]
	public PlayerProgression(PlayerProgression other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerProgression Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerProgression other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public PlayerSeasonalProgression get_CurrentSeason() { }

	public DailyLoginRewardTrackState get_DailyLoginRewardTrack() { }

	public RepeatedField<DailyQuestProgression> get_DailyQuests() { }

	public static MessageDescriptor get_Descriptor() { }

	public StatSourceCollection get_GlobalStatSource() { }

	public PlayerSeasonalProgression get_LastPlayedSeason() { }

	public static MessageParser<PlayerProgression> get_Parser() { }

	public ProgressionState get_ProvingGrounds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerProgression other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CurrentSeason(PlayerSeasonalProgression value) { }

	public void set_DailyLoginRewardTrack(DailyLoginRewardTrackState value) { }

	public void set_GlobalStatSource(StatSourceCollection value) { }

	public void set_LastPlayedSeason(PlayerSeasonalProgression value) { }

	public void set_ProvingGrounds(ProgressionState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

