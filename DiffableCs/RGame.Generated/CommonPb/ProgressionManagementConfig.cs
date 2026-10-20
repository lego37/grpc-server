namespace CommonPb;

public sealed class ProgressionManagementConfig : IMessage<ProgressionManagementConfig>, IMessage, IEquatable<ProgressionManagementConfig>, IDeepCloneable<ProgressionManagementConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ProgressionManagementConfig <.cctor>b__67_0() { }

	}

	private static readonly MessageParser<ProgressionManagementConfig> _parser; //Field offset: 0x0
	public const int ProgressionConfigsFieldNumber = 9; //Field offset: 0x0
	public const int DailyLoginRewardsTrackFieldNumber = 8; //Field offset: 0x0
	public const int QuestConfigsFieldNumber = 7; //Field offset: 0x0
	public const int DailyQuestsManagementFieldNumber = 6; //Field offset: 0x0
	public const int SeasonManagementFieldNumber = 4; //Field offset: 0x0
	public const int OnboardingGraduationConditionsConfigFieldNumber = 3; //Field offset: 0x0
	public const int QueueRewardConditionsFieldNumber = 5; //Field offset: 0x0
	public const int SoftCurrencyBundleSizesFieldNumber = 2; //Field offset: 0x0
	public const int ProvingGroundsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<SoftCurrencyGrantBundleSize> _repeated_softCurrencyBundleSizes_codec; //Field offset: 0x8
	private static readonly FieldCodec<MatchmakingQueueRewardConditions> _repeated_queueRewardConditions_codec; //Field offset: 0x10
	private static readonly FieldCodec<QuestConfig> _repeated_questConfigs_codec; //Field offset: 0x18
	private static readonly FieldCodec<ProgressionConfig> _repeated_progressionConfigs_codec; //Field offset: 0x20
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProvingGroundsManagementConfig provingGrounds_; //Field offset: 0x18
	private readonly RepeatedField<SoftCurrencyGrantBundleSize> softCurrencyBundleSizes_; //Field offset: 0x20
	private OnboardingGraduationConditionsConfig onboardingGraduationConditionsConfig_; //Field offset: 0x28
	private SeasonManagementConfig seasonManagement_; //Field offset: 0x30
	private readonly RepeatedField<MatchmakingQueueRewardConditions> queueRewardConditions_; //Field offset: 0x38
	private DailyQuestsManagementConfig dailyQuestsManagement_; //Field offset: 0x40
	private readonly RepeatedField<QuestConfig> questConfigs_; //Field offset: 0x48
	private DailyLoginRewardTrackConfig dailyLoginRewardsTrack_; //Field offset: 0x50
	private readonly RepeatedField<ProgressionConfig> progressionConfigs_; //Field offset: 0x58

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackConfig DailyLoginRewardsTrack
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public DailyQuestsManagementConfig DailyQuestsManagement
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public OnboardingGraduationConditionsConfig OnboardingGraduationConditionsConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ProgressionManagementConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProgressionConfig> ProgressionConfigs
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ProvingGroundsManagementConfig ProvingGrounds
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<QuestConfig> QuestConfigs
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<MatchmakingQueueRewardConditions> QueueRewardConditions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public SeasonManagementConfig SeasonManagement
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<SoftCurrencyGrantBundleSize> SoftCurrencyBundleSizes
	{
		 get { } //Length: 5
	}

	private static ProgressionManagementConfig() { }

	[DebuggerNonUserCode]
	public ProgressionManagementConfig() { }

	[DebuggerNonUserCode]
	public ProgressionManagementConfig(ProgressionManagementConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ProgressionManagementConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ProgressionManagementConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public DailyLoginRewardTrackConfig get_DailyLoginRewardsTrack() { }

	public DailyQuestsManagementConfig get_DailyQuestsManagement() { }

	public static MessageDescriptor get_Descriptor() { }

	public OnboardingGraduationConditionsConfig get_OnboardingGraduationConditionsConfig() { }

	public static MessageParser<ProgressionManagementConfig> get_Parser() { }

	public RepeatedField<ProgressionConfig> get_ProgressionConfigs() { }

	public ProvingGroundsManagementConfig get_ProvingGrounds() { }

	public RepeatedField<QuestConfig> get_QuestConfigs() { }

	public RepeatedField<MatchmakingQueueRewardConditions> get_QueueRewardConditions() { }

	public SeasonManagementConfig get_SeasonManagement() { }

	public RepeatedField<SoftCurrencyGrantBundleSize> get_SoftCurrencyBundleSizes() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ProgressionManagementConfig other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DailyLoginRewardsTrack(DailyLoginRewardTrackConfig value) { }

	public void set_DailyQuestsManagement(DailyQuestsManagementConfig value) { }

	public void set_OnboardingGraduationConditionsConfig(OnboardingGraduationConditionsConfig value) { }

	public void set_ProvingGrounds(ProvingGroundsManagementConfig value) { }

	public void set_SeasonManagement(SeasonManagementConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

