namespace Uncapped;

public class TailoredUXTracking : ISteamRemoteFileDataAccessor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UnitType, Boolean> <>9__49_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ReprocessInventory>b__49_2(UnitType u) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public TailoredUXTracking <>4__this; //Field offset: 0x10
		public List<QuestRuntimeState> dailyQuests; //Field offset: 0x18
		public List<QuestRuntimeState> weeklyQuests; //Field offset: 0x20

		public <>c__DisplayClass30_0() { }

		internal bool <CleanUpStaleQuests>b__0(long questId) { }

		internal bool <CleanUpStaleQuests>b__1(long questId) { }

		internal bool <CleanUpStaleQuests>b__2(long questId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		public List<UInt32> allUnitOwnerships; //Field offset: 0x10

		public <>c__DisplayClass49_0() { }

		internal bool <ReprocessInventory>b__0(uint unitId) { }

	}

	internal class SerializedData
	{
		public UInt32[] KnownUnitOwnerships; //Field offset: 0x10
		public UInt32[] NewUnitOwnerships; //Field offset: 0x18
		public Int64[] NewQuestsList; //Field offset: 0x20
		public Int64[] ActiveQuestsList; //Field offset: 0x28
		public Int64[] CompletedQuestsList; //Field offset: 0x30
		public long CompletedMainMenuTutorials; //Field offset: 0x38
		public ProvingGroundsBotMatchSetting ProvingGroundsBotMatchSetting; //Field offset: 0x40
		public UInt32[] PresentedDailyLoginRewardIds; //Field offset: 0x48
		public long ReceivedSurveys; //Field offset: 0x50
		public long OpenedSurveys; //Field offset: 0x58

		public SerializedData() { }

	}

	private AccountService _accountService; //Field offset: 0x10
	[SerializeField]
	private List<UInt32> _knownUnitOwnerships; //Field offset: 0x18
	[SerializeField]
	private List<UInt32> _newUnitOwnerships; //Field offset: 0x20
	[SerializeField]
	private List<Int64> _newQuestsList; //Field offset: 0x28
	[SerializeField]
	private List<Int64> _activeQuestsList; //Field offset: 0x30
	[SerializeField]
	private List<Int64> _completedQuestsList; //Field offset: 0x38
	[SerializeField]
	private long _completedMainMenuTutorials; //Field offset: 0x40
	[SerializeField]
	private ProvingGroundsBotMatchSetting _provingGroundsBotMatchSetting; //Field offset: 0x48
	[SerializeField]
	private List<UInt32> _presentedDailyLoginRewardIds; //Field offset: 0x50
	private ReadOnlyCollection<UInt32> _readOnlyPresentedDailyLoginRewardIds; //Field offset: 0x58
	[SerializeField]
	private long _receivedSurveys; //Field offset: 0x60
	[SerializeField]
	private long _openedSurveys; //Field offset: 0x68
	[CompilerGenerated]
	private Action DataChanged; //Field offset: 0x70

	public override event Action DataChanged
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public TailoredUXTracking() { }

	[CompilerGenerated]
	internal static bool <ReprocessInventory>g__IsListBSubsetOfListA|49_1(IList<UInt32> a, IList<UInt32> b) { }

	[CompilerGenerated]
	public override void add_DataChanged(Action value) { }

	public void AddPresentedDailyRewardIds(List<UInt32> ids) { }

	public void ApplyDependencies(IMenuDependenciesProvider menuDeps) { }

	public void CleanUpStaleQuests(List<QuestRuntimeState> dailyQuests, List<QuestRuntimeState> weeklyQuests) { }

	public void ClearMainMenuTutorialCompleteFlags() { }

	public void ClearPresentedDailyRewardIds() { }

	public void ClearProvingGroundsBotGameSetting() { }

	public void ClearSurveyOpenedFlags() { }

	public void ClearSurveyReceivedFlags() { }

	private bool ContainsQuestId(List<QuestRuntimeState> quests, long questInstanceId) { }

	public ReadOnlyCollection<UInt32> GetPresentedDailyRewardIds() { }

	public ProvingGroundsBotMatchSetting GetProvingGroundsBotMatchSetting() { }

	public bool HasSurveyBeenOpened(SurveyNumber surveyNumber) { }

	public bool HasSurveyBeenReceived(SurveyNumber surveyNumber) { }

	public bool IsActiveQuest(long questInstanceId) { }

	public bool IsCompletedQuest(long questInstanceId) { }

	public bool IsMainMenuTutorialComplete(MainMenuTutorialFlags flag) { }

	public bool IsNewQuest(long questInstanceId) { }

	public bool IsNewUnit(uint unitId) { }

	public void MarkAsViewed(long questInstanceId) { }

	private void OnInventoryChanged(SteamInventoryUpdatedSignal signal) { }

	[CompilerGenerated]
	public override void remove_DataChanged(Action value) { }

	public bool RemoveNewUnitDesignation(uint unitId) { }

	private void ReprocessInventory() { }

	public void ResetForceMakeAllUnitsNew() { }

	public void SetMainMenuTutorialComplete(MainMenuTutorialFlags flag) { }

	public void SetSurveyOpened(SurveyNumber surveyNumber) { }

	public void SetSurveyReceived(SurveyNumber surveyNumber) { }

	private long SurveyNumberEnumToBitflag(SurveyNumber surveyNumber) { }

	private override object Uncapped.UncappedSteamRemoteStorageSync.ISteamRemoteFileDataAccessor.BuildSerializedData() { }

	private override void Uncapped.UncappedSteamRemoteStorageSync.ISteamRemoteFileDataAccessor.Reset() { }

	private override void Uncapped.UncappedSteamRemoteStorageSync.ISteamRemoteFileDataAccessor.SetFromSerializedData(object data) { }

	private override void Uncapped.UncappedSteamRemoteStorageSync.ISteamRemoteFileDataAccessor.Setup() { }

	public void UpdateBotGameFlag(bool isFakePracticeVAI) { }

	public void UpdateBotGameHandleName(string name) { }

	public void UpdateQuest(QuestRuntimeState questState) { }

	public void UpdateQuests(List<QuestRuntimeState> questList) { }

	private bool WriteBack() { }

}

