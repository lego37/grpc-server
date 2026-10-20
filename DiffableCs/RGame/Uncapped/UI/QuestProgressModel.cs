namespace Uncapped.UI;

public class QuestProgressModel
{
	public List<QuestRuntimeState> DailyQuests; //Field offset: 0x10
	public List<QuestRuntimeState> WeeklyQuests; //Field offset: 0x18
	public IQuestFilter QuestFilter; //Field offset: 0x20
	public ulong MatchTotalXpReward; //Field offset: 0x28
	public bool IsPlayerAFK; //Field offset: 0x30
	public ulong MatchXpBonus; //Field offset: 0x38

	public QuestProgressModel() { }

}

