namespace Uncapped;

public class WeeklyQuestsProgression
{
	private List<QuestState> _questStates; //Field offset: 0x10
	public List<QuestState> Quests; //Field offset: 0x18

	private WeeklyQuestsProgression() { }

	public static WeeklyQuestsProgression CreateFromProto(WeeklyQuestsProgression questProgression) { }

}

