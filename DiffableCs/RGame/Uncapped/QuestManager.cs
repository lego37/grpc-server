namespace Uncapped;

public class QuestManager
{
	private List<QuestRuntimeState> _dailyQuests; //Field offset: 0x10
	private List<QuestRuntimeState> _weeklyQuests; //Field offset: 0x18
	private QuestFilterManager _questFilterManager; //Field offset: 0x20
	private TailoredUXManager _tailoredUXManager; //Field offset: 0x28
	public Action OnQuestListUpdate; //Field offset: 0x30

	public List<QuestRuntimeState> DailyQuests
	{
		 get { } //Length: 5
	}

	public List<QuestRuntimeState> WeeklyQuests
	{
		 get { } //Length: 5
	}

	public QuestManager(TailoredUXManager tailoredUXManager) { }

	public void AddQuest(QuestRuntimeState questRuntimeState) { }

	public void AddQuestFromProto(QuestRuntimeState questRuntimeStateProto) { }

	public void CleanUpQuests() { }

	private int CompareFinalizedQuestByTimestamp(QuestRuntimeState x, QuestRuntimeState y) { }

	private int CompareQuestByProgress(QuestRuntimeState x, QuestRuntimeState y) { }

	private QuestRuntimeState FindQuestRuntime(List<QuestRuntimeState> questList, long instanceId) { }

	public void FlushQuestInfo() { }

	public void ForceQuestUiUpdate() { }

	public List<QuestRuntimeState> get_DailyQuests() { }

	public List<QuestRuntimeState> get_WeeklyQuests() { }

	public IQuestFilter GetQuestFilter(QuestFilterType type) { }

	private void RemoveCompletedQuests(List<QuestRuntimeState> quests) { }

	public void Reset() { }

	public void SortQuests() { }

	public void UpdateState(StatSourceCollection statCollection) { }

	public void UpdateStateFromProto(QuestState questStateProto, StatSourceCollection statSource) { }

}

