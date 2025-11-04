namespace Uncapped;

public class TailoredUXManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public UnitType unit; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal bool <AnyNewUnitsInSet>b__0(IntKey<UnitType> u) { }

	}

	private static readonly CriterionStat TotalGamesPlayed; //Field offset: 0x0
	private SignalRouter _signalRouter; //Field offset: 0x10
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x18
	private IMenuFlowController _flowController; //Field offset: 0x20
	private IDeckSelector _deckSelector; //Field offset: 0x28
	private TailoredUXConfiguration _config; //Field offset: 0x30
	private AccountService _accountService; //Field offset: 0x38
	private FrontServerIntegration _frontServer; //Field offset: 0x40

	private static TailoredUXManager() { }

	public TailoredUXManager() { }

	[CompilerGenerated]
	private void <Init>b__8_0(ReturnedToMainMenuSignal _) { }

	public void AddPresentedDailyRewardIds(List<UInt32> ids) { }

	public bool AnyNewUnitsInSet(IEnumerable<UnitType> units) { }

	public void CleanUpStaleQuests(List<QuestRuntimeState> dailyQuests, List<QuestRuntimeState> weeklyQuests) { }

	public void ClearMainMenuTutorialCompleteFlags() { }

	public void ClearMainMenuTutorialCompleteFlags(CommandArg[] _) { }

	public void ClearPresentedDailyRewardIds() { }

	public void ClearProvingGroundsBotGameSetting() { }

	public void ClearSurveyOpenedFlags() { }

	public void ClearSurveyOpenedFlags(CommandArg[] _) { }

	public void ClearSurveyReceivedFlags() { }

	public void ClearSurveyReceivedFlags(CommandArg[] _) { }

	public void DebugClearProgression() { }

	public bool DoesPlayerHaveAnyNewUnits() { }

	public void FlushQuestInfo() { }

	public ReadOnlyCollection<UInt32> GetPresentedDailyRewardIds() { }

	public ProvingGroundsBotMatchSetting GetProvingGroundsBotMatchSetting() { }

	public void HandleSeenUnitsChanged(IntKey<UnitType> newSeenUnitToMark) { }

	public bool HasSurveyBeenOpened(SurveyNumber surveyNumber) { }

	public bool HasSurveyBeenReceived(SurveyNumber surveyNumber) { }

	public void Init(IMenuDependenciesProvider menuDeps) { }

	public bool IsActiveQuest(QuestRuntimeState quest) { }

	private bool IsMainMenu(IntKey<UIPrefabType> target) { }

	public bool IsMainMenuTutorialComplete(MainMenuTutorialFlags flag) { }

	public bool IsNewQuest(QuestRuntimeState quest) { }

	public bool IsNewUnit(IntKey<UnitType> unitType) { }

	public bool IsQuestComplete(QuestRuntimeState quest) { }

	public bool IsTailoredUXEffectActive(UXTailoringType type) { }

	public void MarkQuestAsViewed(QuestRuntimeState quest) { }

	public void MarkQuestsViewed(List<QuestRuntimeState> quests) { }

	private void OnFlowGraphMenuNavigationComplete(UIFlowGraphNavigationCompleteSignal nav) { }

	private void OnStaticGameDataUpdated(StaticGameData _) { }

	private void Post(UXTailoringType type) { }

	private void PostTailoredUXSignals() { }

	public void RemoveAllAssignedUnitsFromFile() { }

	public void SetMainMenuTutorialComplete(MainMenuTutorialFlags flag) { }

	public void SetSurveyOpened(SurveyNumber surveyNumber) { }

	public void SetSurveyReceived(SurveyNumber surveyNumber) { }

	public void UpdateBotGameFlag(bool isFakePracticeVAI) { }

	public void UpdateBotGameHandleName(string name) { }

	public void UpdateProvingGroundsBotGameSetting(string gameName, bool isFakePracticeVAI) { }

	public void UpdateQuest(QuestRuntimeState quest) { }

	public void UpdateQuests(List<QuestRuntimeState> quests) { }

	private void UpdateTailoredUX() { }

	public void WriteProvingGroundsBotGameSetting() { }

}

