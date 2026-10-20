namespace Uncapped;

public class QuestFilterManager
{
	private AllQuestsFilter _allQuestsFilter; //Field offset: 0x10
	private CurrentQuestsFilter _currentQuestsFilter; //Field offset: 0x18
	private CompletedQuestsFilter _completedQuestsFilter; //Field offset: 0x19
	private ActiveQuestsFilter _activeQuestsFilter; //Field offset: 0x20
	private TailoredUXManager _tailoredUXManager; //Field offset: 0x28

	public QuestFilterManager(TailoredUXManager tailoredUXManager) { }

	public IQuestFilter GetQuestFilter(QuestFilterType type) { }

}

