namespace FrontPb;

public sealed class DebugCommandNotification : IMessage<DebugCommandNotification>, IMessage, IEquatable<DebugCommandNotification>, IDeepCloneable<DebugCommandNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugCommandNotification <.cctor>b__136_0() { }

	}

	internal enum DebugCommandOneofCase
	{
		None = 0,
		ClearProgression = 10,
		ModifyStatSource = 11,
		ClearFeatureFlags = 12,
		SetFeatureFlag = 13,
		SetExternalRating = 14,
		SetServerTimeTravel = 15,
		ClearMatchmakingRating = 16,
		SetMatchmakingRating = 17,
		ForceGrantQuests = 18,
		ForceAbQuestGroup = 19,
		CompleteAllQuests = 20,
		ForceAbLosingBotPgProb = 21,
		ForceAbLosingBotPostGradGroup = 22,
		ForceAbLosingBotPostPgGroup = 23,
		ForceAbFtueGradCondsGroup = 24,
		ForceAbBattlepassXpMultiplier = 25,
		AddJudgeTiming = 26,
		ForceNextDailyLoginRewardGrant = 27,
		ForceServerBasedDisconnect = 28,
		ForceAbFtueGradConds = 29,
		ForceAbPostGradLosingBotProb = 30,
		ResetFulfilledTwitchDrops = 31,
		ForceAbPgProgressionGroup = 32,
		ForceAbPgBotDifficultyGroup = 33,
		FakeSocialLinkRewards = 34,
		ForceAbShowIntelBarAtStart = 35,
		ClearSurveyStatus = 36,
	}

	private static readonly MessageParser<DebugCommandNotification> _parser; //Field offset: 0x0
	public const int ClearSurveyStatusFieldNumber = 36; //Field offset: 0x0
	public const int ForceAbShowIntelBarAtStartFieldNumber = 35; //Field offset: 0x0
	public const int FakeSocialLinkRewardsFieldNumber = 34; //Field offset: 0x0
	public const int ForceAbPgBotDifficultyGroupFieldNumber = 33; //Field offset: 0x0
	public const int ForceAbPgProgressionGroupFieldNumber = 32; //Field offset: 0x0
	public const int ResetFulfilledTwitchDropsFieldNumber = 31; //Field offset: 0x0
	public const int ForceAbPostGradLosingBotProbFieldNumber = 30; //Field offset: 0x0
	public const int ForceAbFtueGradCondsFieldNumber = 29; //Field offset: 0x0
	public const int ForceServerBasedDisconnectFieldNumber = 28; //Field offset: 0x0
	public const int ForceNextDailyLoginRewardGrantFieldNumber = 27; //Field offset: 0x0
	public const int AddJudgeTimingFieldNumber = 26; //Field offset: 0x0
	public const int ForceAbBattlepassXpMultiplierFieldNumber = 25; //Field offset: 0x0
	public const int ForceAbFtueGradCondsGroupFieldNumber = 24; //Field offset: 0x0
	public const int ForceAbLosingBotPostPgGroupFieldNumber = 23; //Field offset: 0x0
	public const int ForceAbLosingBotPgProbFieldNumber = 21; //Field offset: 0x0
	public const int CompleteAllQuestsFieldNumber = 20; //Field offset: 0x0
	public const int ForceAbQuestGroupFieldNumber = 19; //Field offset: 0x0
	public const int ForceGrantQuestsFieldNumber = 18; //Field offset: 0x0
	public const int SetMatchmakingRatingFieldNumber = 17; //Field offset: 0x0
	public const int ClearMatchmakingRatingFieldNumber = 16; //Field offset: 0x0
	public const int SetServerTimeTravelFieldNumber = 15; //Field offset: 0x0
	public const int SetExternalRatingFieldNumber = 14; //Field offset: 0x0
	public const int SetFeatureFlagFieldNumber = 13; //Field offset: 0x0
	public const int ClearFeatureFlagsFieldNumber = 12; //Field offset: 0x0
	public const int ModifyStatSourceFieldNumber = 11; //Field offset: 0x0
	public const int ClearProgressionFieldNumber = 10; //Field offset: 0x0
	public const int ForceAbLosingBotPostGradGroupFieldNumber = 22; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object debugCommand_; //Field offset: 0x18
	private DebugCommandOneofCase debugCommandCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public DebugAddJudgeTimingCommand AddJudgeTiming
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugClearFeatureFlagsCommand ClearFeatureFlags
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugClearMatchmakingRatingCommand ClearMatchmakingRating
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugClearProgressionCommand ClearProgression
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugClearSurveyStatusCommand ClearSurveyStatus
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugCompleteAllQuestsCommand CompleteAllQuests
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugCommandOneofCase DebugCommandCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public DebugFakeSocialLinkRewardsCommand FakeSocialLinkRewards
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABBattlePassXPMultiplierCommand ForceAbBattlepassXpMultiplier
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABFTUEGradCondsCommand ForceAbFtueGradConds
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABFTUEGradCondsGroupCommand ForceAbFtueGradCondsGroup
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABLosingBotProbabilityInPGCommand ForceAbLosingBotPgProb
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABPostGradLosingBotGroupCommand ForceAbLosingBotPostGradGroup
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABPostPGLosingBotGroupCommand ForceAbLosingBotPostPgGroup
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABPGBotDifficultyGroupCommand ForceAbPgBotDifficultyGroup
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABPGProgressionGroupCommand ForceAbPgProgressionGroup
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABPostGradLosingBotProbCommand ForceAbPostGradLosingBotProb
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABQuestGroupCommand ForceAbQuestGroup
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceABShowIntelBarAtStartCommand ForceAbShowIntelBarAtStart
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceGrantQuestsCommand ForceGrantQuests
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceNextDailyLoginRewardGrantCommand ForceNextDailyLoginRewardGrant
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugForceServerBasedDisconnectCommand ForceServerBasedDisconnect
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugModifyStatSourceCommand ModifyStatSource
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugCommandNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public DebugResetFulfilledTwitchDropsCommand ResetFulfilledTwitchDrops
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugSetExternalRatingCommand SetExternalRating
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugSetFeatureFlagCommand SetFeatureFlag
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugSetMatchmakingRatingCommand SetMatchmakingRating
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugSetServerTimeTravelCommand SetServerTimeTravel
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static DebugCommandNotification() { }

	[DebuggerNonUserCode]
	public DebugCommandNotification() { }

	[DebuggerNonUserCode]
	public DebugCommandNotification(DebugCommandNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearDebugCommand() { }

	[DebuggerNonUserCode]
	public override DebugCommandNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugCommandNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public DebugAddJudgeTimingCommand get_AddJudgeTiming() { }

	public DebugClearFeatureFlagsCommand get_ClearFeatureFlags() { }

	public DebugClearMatchmakingRatingCommand get_ClearMatchmakingRating() { }

	public DebugClearProgressionCommand get_ClearProgression() { }

	public DebugClearSurveyStatusCommand get_ClearSurveyStatus() { }

	public DebugCompleteAllQuestsCommand get_CompleteAllQuests() { }

	public DebugCommandOneofCase get_DebugCommandCase() { }

	public static MessageDescriptor get_Descriptor() { }

	public DebugFakeSocialLinkRewardsCommand get_FakeSocialLinkRewards() { }

	public DebugForceABBattlePassXPMultiplierCommand get_ForceAbBattlepassXpMultiplier() { }

	public DebugForceABFTUEGradCondsCommand get_ForceAbFtueGradConds() { }

	public DebugForceABFTUEGradCondsGroupCommand get_ForceAbFtueGradCondsGroup() { }

	public DebugForceABLosingBotProbabilityInPGCommand get_ForceAbLosingBotPgProb() { }

	public DebugForceABPostGradLosingBotGroupCommand get_ForceAbLosingBotPostGradGroup() { }

	public DebugForceABPostPGLosingBotGroupCommand get_ForceAbLosingBotPostPgGroup() { }

	public DebugForceABPGBotDifficultyGroupCommand get_ForceAbPgBotDifficultyGroup() { }

	public DebugForceABPGProgressionGroupCommand get_ForceAbPgProgressionGroup() { }

	public DebugForceABPostGradLosingBotProbCommand get_ForceAbPostGradLosingBotProb() { }

	public DebugForceABQuestGroupCommand get_ForceAbQuestGroup() { }

	public DebugForceABShowIntelBarAtStartCommand get_ForceAbShowIntelBarAtStart() { }

	public DebugForceGrantQuestsCommand get_ForceGrantQuests() { }

	public DebugForceNextDailyLoginRewardGrantCommand get_ForceNextDailyLoginRewardGrant() { }

	public DebugForceServerBasedDisconnectCommand get_ForceServerBasedDisconnect() { }

	public DebugModifyStatSourceCommand get_ModifyStatSource() { }

	public static MessageParser<DebugCommandNotification> get_Parser() { }

	public DebugResetFulfilledTwitchDropsCommand get_ResetFulfilledTwitchDrops() { }

	public DebugSetExternalRatingCommand get_SetExternalRating() { }

	public DebugSetFeatureFlagCommand get_SetFeatureFlag() { }

	public DebugSetMatchmakingRatingCommand get_SetMatchmakingRating() { }

	public DebugSetServerTimeTravelCommand get_SetServerTimeTravel() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugCommandNotification other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AddJudgeTiming(DebugAddJudgeTimingCommand value) { }

	public void set_ClearFeatureFlags(DebugClearFeatureFlagsCommand value) { }

	public void set_ClearMatchmakingRating(DebugClearMatchmakingRatingCommand value) { }

	public void set_ClearProgression(DebugClearProgressionCommand value) { }

	public void set_ClearSurveyStatus(DebugClearSurveyStatusCommand value) { }

	public void set_CompleteAllQuests(DebugCompleteAllQuestsCommand value) { }

	public void set_FakeSocialLinkRewards(DebugFakeSocialLinkRewardsCommand value) { }

	public void set_ForceAbBattlepassXpMultiplier(DebugForceABBattlePassXPMultiplierCommand value) { }

	public void set_ForceAbFtueGradConds(DebugForceABFTUEGradCondsCommand value) { }

	public void set_ForceAbFtueGradCondsGroup(DebugForceABFTUEGradCondsGroupCommand value) { }

	public void set_ForceAbLosingBotPgProb(DebugForceABLosingBotProbabilityInPGCommand value) { }

	public void set_ForceAbLosingBotPostGradGroup(DebugForceABPostGradLosingBotGroupCommand value) { }

	public void set_ForceAbLosingBotPostPgGroup(DebugForceABPostPGLosingBotGroupCommand value) { }

	public void set_ForceAbPgBotDifficultyGroup(DebugForceABPGBotDifficultyGroupCommand value) { }

	public void set_ForceAbPgProgressionGroup(DebugForceABPGProgressionGroupCommand value) { }

	public void set_ForceAbPostGradLosingBotProb(DebugForceABPostGradLosingBotProbCommand value) { }

	public void set_ForceAbQuestGroup(DebugForceABQuestGroupCommand value) { }

	public void set_ForceAbShowIntelBarAtStart(DebugForceABShowIntelBarAtStartCommand value) { }

	public void set_ForceGrantQuests(DebugForceGrantQuestsCommand value) { }

	public void set_ForceNextDailyLoginRewardGrant(DebugForceNextDailyLoginRewardGrantCommand value) { }

	public void set_ForceServerBasedDisconnect(DebugForceServerBasedDisconnectCommand value) { }

	public void set_ModifyStatSource(DebugModifyStatSourceCommand value) { }

	public void set_ResetFulfilledTwitchDrops(DebugResetFulfilledTwitchDropsCommand value) { }

	public void set_SetExternalRating(DebugSetExternalRatingCommand value) { }

	public void set_SetFeatureFlag(DebugSetFeatureFlagCommand value) { }

	public void set_SetMatchmakingRating(DebugSetMatchmakingRatingCommand value) { }

	public void set_SetServerTimeTravel(DebugSetServerTimeTravelCommand value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

