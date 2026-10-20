namespace Uncapped;

public class ActiveQuestsFilter : IQuestFilter
{
	private TailoredUXManager _tailoredUXManager; //Field offset: 0x10

	public ActiveQuestsFilter(TailoredUXManager tailoredUXManager) { }

	public override bool Filter(QuestRuntimeState quest) { }

}

