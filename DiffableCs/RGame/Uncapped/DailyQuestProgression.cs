namespace Uncapped;

public class DailyQuestProgression
{
	private QuestState _questState; //Field offset: 0x10
	private StatSourceCollection _statSourceCollection; //Field offset: 0x18

	public QuestState State
	{
		 get { } //Length: 5
	}

	public StatSourceCollection StatsCollection
	{
		 get { } //Length: 5
	}

	private DailyQuestProgression() { }

	public static DailyQuestProgression CreateFromProto(DailyQuestProgression questProgression) { }

	public QuestState get_State() { }

	public StatSourceCollection get_StatsCollection() { }

}

