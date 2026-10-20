namespace GamePb;

public sealed class GlobalConfig : IMessage<GlobalConfig>, IMessage, IEquatable<GlobalConfig>, IDeepCloneable<GlobalConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GlobalConfig <.cctor>b__272_0() { }

	}

	private static readonly MessageParser<GlobalConfig> _parser; //Field offset: 0x0
	public const int SprayCadenceRulesFieldNumber = 37; //Field offset: 0x0
	public const int OutOfCombatFieldNumber = 20; //Field offset: 0x0
	public const int FleeDistanceFieldNumber = 21; //Field offset: 0x0
	public const int HqHealthIncreasePerSupplyFieldNumber = 22; //Field offset: 0x0
	public const int GameLengthFieldNumber = 23; //Field offset: 0x0
	public const int DeckConfigFieldNumber = 24; //Field offset: 0x0
	public const int BalanceOfPowerLengthFieldNumber = 25; //Field offset: 0x0
	public const int PingAdditionalCadenceRulesFieldNumber = 50; //Field offset: 0x0
	public const int SuddenDeathRulesFieldNumber = 26; //Field offset: 0x0
	public const int AllowIssueAnyArmyCommandFieldNumber = 49; //Field offset: 0x0
	public const int GameStartShowDecksLengthFieldNumber = 27; //Field offset: 0x0
	public const int EmoteCadenceRulesFieldNumber = 48; //Field offset: 0x0
	public const int GameStartShowDecksFieldNumber = 28; //Field offset: 0x0
	public const int AllowDualResearchFieldNumber = 47; //Field offset: 0x0
	public const int HqEntityTypeFieldNumber = 18; //Field offset: 0x0
	public const int DelayedCommandTimeFieldNumber = 29; //Field offset: 0x0
	public const int SurrenderCooldownTimeFieldNumber = 30; //Field offset: 0x0
	public const int HqShockwaveDelayFieldNumber = 45; //Field offset: 0x0
	public const int PingCadenceRulesFieldNumber = 31; //Field offset: 0x0
	public const int HqShockwaveSpeedFieldNumber = 44; //Field offset: 0x0
	public const int GameFiltersFieldNumber = 32; //Field offset: 0x0
	public const int HqShockwaveRadiusFieldNumber = 43; //Field offset: 0x0
	public const int MaxQueuedCommandsFieldNumber = 33; //Field offset: 0x0
	public const int Player0AlwaysWinBalanceOfPowerFieldNumber = 42; //Field offset: 0x0
	public const int AllowSpawnCheatFieldNumber = 34; //Field offset: 0x0
	public const int ShowDynamicTutorialFieldNumber = 41; //Field offset: 0x0
	public const int AllowBuildAnyArmyExpansionFieldNumber = 35; //Field offset: 0x0
	public const int AiAutoJoinFieldNumber = 40; //Field offset: 0x0
	public const int HideGameClockFieldNumber = 36; //Field offset: 0x0
	public const int AllowResourcesCheatFieldNumber = 39; //Field offset: 0x0
	public const int StickyTargetForgetRangeFieldNumber = 46; //Field offset: 0x0
	public const int HqFundBaseMultiplierFieldNumber = 17; //Field offset: 0x0
	public const int TimeUntilOutOfCombatFieldNumber = 19; //Field offset: 0x0
	public const int InheritLabelsToLingerVisionFieldNumber = 16; //Field offset: 0x0
	public const int MaxEntityFollowDistanceFieldNumber = 1; //Field offset: 0x0
	public const int MinEntityAgroRangeFieldNumber = 2; //Field offset: 0x0
	public const int CallForHelpDistanceFieldNumber = 3; //Field offset: 0x0
	public const int ActivationTimeFieldNumber = 4; //Field offset: 0x0
	public const int StartingAmountPrimaryResourceFieldNumber = 5; //Field offset: 0x0
	public const int StartingAmountSecondaryResourceFieldNumber = 6; //Field offset: 0x0
	public const int IdleTimeBeforeReturningToOriginFieldNumber = 7; //Field offset: 0x0
	public const int IdleTimeAfterArrivalAcceptingDisplacementFieldNumber = 8; //Field offset: 0x0
	public const int VisionLingerTimeFieldNumber = 9; //Field offset: 0x0
	public const int WorkerBuildTimeFieldNumber = 11; //Field offset: 0x0
	public const int SupplyCapacityFieldNumber = 12; //Field offset: 0x0
	public const int WorkerEntityTypeFieldNumber = 10; //Field offset: 0x0
	public const int IsFtueModeFieldNumber = 38; //Field offset: 0x0
	public const int FlyingHeightFieldNumber = 15; //Field offset: 0x0
	public const int ExpansionBuiltEntityTypeFieldNumber = 13; //Field offset: 0x0
	public const int ExpansionDormantEntityTypeFieldNumber = 14; //Field offset: 0x0
	private static readonly FieldCodec<SuddenDeathRules> _repeated_suddenDeathRules_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long maxEntityFollowDistance_; //Field offset: 0x18
	private long minEntityAgroRange_; //Field offset: 0x20
	private long callForHelpDistance_; //Field offset: 0x28
	private long activationTime_; //Field offset: 0x30
	private long startingAmountPrimaryResource_; //Field offset: 0x38
	private long startingAmountSecondaryResource_; //Field offset: 0x40
	private long idleTimeBeforeReturningToOrigin_; //Field offset: 0x48
	private long idleTimeAfterArrivalAcceptingDisplacement_; //Field offset: 0x50
	private long visionLingerTime_; //Field offset: 0x58
	private uint workerEntityType_; //Field offset: 0x60
	private long workerBuildTime_; //Field offset: 0x68
	private long supplyCapacity_; //Field offset: 0x70
	private uint expansionBuiltEntityType_; //Field offset: 0x78
	private uint expansionDormantEntityType_; //Field offset: 0x7C
	private long flyingHeight_; //Field offset: 0x80
	private bool inheritLabelsToLingerVision_; //Field offset: 0x88
	private long hqFundBaseMultiplier_; //Field offset: 0x90
	private uint hqEntityType_; //Field offset: 0x98
	private long timeUntilOutOfCombat_; //Field offset: 0xA0
	private GlobalOutOfCombat outOfCombat_; //Field offset: 0xA8
	private long fleeDistance_; //Field offset: 0xB0
	private long hqHealthIncreasePerSupply_; //Field offset: 0xB8
	private long gameLength_; //Field offset: 0xC0
	private DeckConfig deckConfig_; //Field offset: 0xC8
	private long balanceOfPowerLength_; //Field offset: 0xD0
	private readonly RepeatedField<SuddenDeathRules> suddenDeathRules_; //Field offset: 0xD8
	private long gameStartShowDecksLength_; //Field offset: 0xE0
	private bool gameStartShowDecks_; //Field offset: 0xE8
	private long delayedCommandTime_; //Field offset: 0xF0
	private long surrenderCooldownTime_; //Field offset: 0xF8
	private CadenceRules pingCadenceRules_; //Field offset: 0x100
	private GameFilters gameFilters_; //Field offset: 0x108
	private int maxQueuedCommands_; //Field offset: 0x110
	private bool allowSpawnCheat_; //Field offset: 0x114
	private bool allowBuildAnyArmyExpansion_; //Field offset: 0x115
	private bool hideGameClock_; //Field offset: 0x116
	private CadenceRules sprayCadenceRules_; //Field offset: 0x118
	private bool isFtueMode_; //Field offset: 0x120
	private bool allowResourcesCheat_; //Field offset: 0x121
	private bool aiAutoJoin_; //Field offset: 0x122
	private bool showDynamicTutorial_; //Field offset: 0x123
	private bool player0AlwaysWinBalanceOfPower_; //Field offset: 0x124
	private long hqShockwaveRadius_; //Field offset: 0x128
	private long hqShockwaveSpeed_; //Field offset: 0x130
	private long hqShockwaveDelay_; //Field offset: 0x138
	private long stickyTargetForgetRange_; //Field offset: 0x140
	private bool allowDualResearch_; //Field offset: 0x148
	private CadenceRules emoteCadenceRules_; //Field offset: 0x150
	private bool allowIssueAnyArmyCommand_; //Field offset: 0x158
	private CadenceRules pingAdditionalCadenceRules_; //Field offset: 0x160

	[DebuggerNonUserCode]
	public long ActivationTime
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public bool AiAutoJoin
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public bool AllowBuildAnyArmyExpansion
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public bool AllowDualResearch
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public bool AllowIssueAnyArmyCommand
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public bool AllowResourcesCheat
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public bool AllowSpawnCheat
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public long BalanceOfPowerLength
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long CallForHelpDistance
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public DeckConfig DeckConfig
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public long DelayedCommandTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public CadenceRules EmoteCadenceRules
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint ExpansionBuiltEntityType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint ExpansionDormantEntityType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long FleeDistance
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long FlyingHeight
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public GameFilters GameFilters
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public long GameLength
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public bool GameStartShowDecks
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public long GameStartShowDecksLength
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public bool HideGameClock
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint HqEntityType
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public long HqFundBaseMultiplier
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long HqHealthIncreasePerSupply
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long HqShockwaveDelay
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long HqShockwaveRadius
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long HqShockwaveSpeed
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long IdleTimeAfterArrivalAcceptingDisplacement
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long IdleTimeBeforeReturningToOrigin
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public bool InheritLabelsToLingerVision
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public bool IsFtueMode
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public long MaxEntityFollowDistance
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public int MaxQueuedCommands
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public long MinEntityAgroRange
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public GlobalOutOfCombat OutOfCombat
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<GlobalConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public CadenceRules PingAdditionalCadenceRules
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public CadenceRules PingCadenceRules
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool Player0AlwaysWinBalanceOfPower
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public bool ShowDynamicTutorial
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public CadenceRules SprayCadenceRules
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public long StartingAmountPrimaryResource
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long StartingAmountSecondaryResource
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long StickyTargetForgetRange
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public RepeatedField<SuddenDeathRules> SuddenDeathRules
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long SupplyCapacity
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long SurrenderCooldownTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long TimeUntilOutOfCombat
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long VisionLingerTime
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long WorkerBuildTime
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public uint WorkerEntityType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static GlobalConfig() { }

	[DebuggerNonUserCode]
	public GlobalConfig() { }

	[DebuggerNonUserCode]
	public GlobalConfig(GlobalConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GlobalConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GlobalConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public long get_ActivationTime() { }

	public bool get_AiAutoJoin() { }

	public bool get_AllowBuildAnyArmyExpansion() { }

	public bool get_AllowDualResearch() { }

	public bool get_AllowIssueAnyArmyCommand() { }

	public bool get_AllowResourcesCheat() { }

	public bool get_AllowSpawnCheat() { }

	public long get_BalanceOfPowerLength() { }

	public long get_CallForHelpDistance() { }

	public DeckConfig get_DeckConfig() { }

	public long get_DelayedCommandTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public CadenceRules get_EmoteCadenceRules() { }

	public uint get_ExpansionBuiltEntityType() { }

	public uint get_ExpansionDormantEntityType() { }

	public long get_FleeDistance() { }

	public long get_FlyingHeight() { }

	public GameFilters get_GameFilters() { }

	public long get_GameLength() { }

	public bool get_GameStartShowDecks() { }

	public long get_GameStartShowDecksLength() { }

	public bool get_HideGameClock() { }

	public uint get_HqEntityType() { }

	public long get_HqFundBaseMultiplier() { }

	public long get_HqHealthIncreasePerSupply() { }

	public long get_HqShockwaveDelay() { }

	public long get_HqShockwaveRadius() { }

	public long get_HqShockwaveSpeed() { }

	public long get_IdleTimeAfterArrivalAcceptingDisplacement() { }

	public long get_IdleTimeBeforeReturningToOrigin() { }

	public bool get_InheritLabelsToLingerVision() { }

	public bool get_IsFtueMode() { }

	public long get_MaxEntityFollowDistance() { }

	public int get_MaxQueuedCommands() { }

	public long get_MinEntityAgroRange() { }

	public GlobalOutOfCombat get_OutOfCombat() { }

	public static MessageParser<GlobalConfig> get_Parser() { }

	public CadenceRules get_PingAdditionalCadenceRules() { }

	public CadenceRules get_PingCadenceRules() { }

	public bool get_Player0AlwaysWinBalanceOfPower() { }

	public bool get_ShowDynamicTutorial() { }

	public CadenceRules get_SprayCadenceRules() { }

	public long get_StartingAmountPrimaryResource() { }

	public long get_StartingAmountSecondaryResource() { }

	public long get_StickyTargetForgetRange() { }

	public RepeatedField<SuddenDeathRules> get_SuddenDeathRules() { }

	public long get_SupplyCapacity() { }

	public long get_SurrenderCooldownTime() { }

	public long get_TimeUntilOutOfCombat() { }

	public long get_VisionLingerTime() { }

	public long get_WorkerBuildTime() { }

	public uint get_WorkerEntityType() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GlobalConfig other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ActivationTime(long value) { }

	public void set_AiAutoJoin(bool value) { }

	public void set_AllowBuildAnyArmyExpansion(bool value) { }

	public void set_AllowDualResearch(bool value) { }

	public void set_AllowIssueAnyArmyCommand(bool value) { }

	public void set_AllowResourcesCheat(bool value) { }

	public void set_AllowSpawnCheat(bool value) { }

	public void set_BalanceOfPowerLength(long value) { }

	public void set_CallForHelpDistance(long value) { }

	public void set_DeckConfig(DeckConfig value) { }

	public void set_DelayedCommandTime(long value) { }

	public void set_EmoteCadenceRules(CadenceRules value) { }

	public void set_ExpansionBuiltEntityType(uint value) { }

	public void set_ExpansionDormantEntityType(uint value) { }

	public void set_FleeDistance(long value) { }

	public void set_FlyingHeight(long value) { }

	public void set_GameFilters(GameFilters value) { }

	public void set_GameLength(long value) { }

	public void set_GameStartShowDecks(bool value) { }

	public void set_GameStartShowDecksLength(long value) { }

	public void set_HideGameClock(bool value) { }

	public void set_HqEntityType(uint value) { }

	public void set_HqFundBaseMultiplier(long value) { }

	public void set_HqHealthIncreasePerSupply(long value) { }

	public void set_HqShockwaveDelay(long value) { }

	public void set_HqShockwaveRadius(long value) { }

	public void set_HqShockwaveSpeed(long value) { }

	public void set_IdleTimeAfterArrivalAcceptingDisplacement(long value) { }

	public void set_IdleTimeBeforeReturningToOrigin(long value) { }

	public void set_InheritLabelsToLingerVision(bool value) { }

	public void set_IsFtueMode(bool value) { }

	public void set_MaxEntityFollowDistance(long value) { }

	public void set_MaxQueuedCommands(int value) { }

	public void set_MinEntityAgroRange(long value) { }

	public void set_OutOfCombat(GlobalOutOfCombat value) { }

	public void set_PingAdditionalCadenceRules(CadenceRules value) { }

	public void set_PingCadenceRules(CadenceRules value) { }

	public void set_Player0AlwaysWinBalanceOfPower(bool value) { }

	public void set_ShowDynamicTutorial(bool value) { }

	public void set_SprayCadenceRules(CadenceRules value) { }

	public void set_StartingAmountPrimaryResource(long value) { }

	public void set_StartingAmountSecondaryResource(long value) { }

	public void set_StickyTargetForgetRange(long value) { }

	public void set_SupplyCapacity(long value) { }

	public void set_SurrenderCooldownTime(long value) { }

	public void set_TimeUntilOutOfCombat(long value) { }

	public void set_VisionLingerTime(long value) { }

	public void set_WorkerBuildTime(long value) { }

	public void set_WorkerEntityType(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

