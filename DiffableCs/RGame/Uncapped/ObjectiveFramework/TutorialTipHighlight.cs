namespace Uncapped.ObjectiveFramework;

public class TutorialTipHighlight : IObjectiveMeta
{
	public TutorialTipHighlightElement HighlightTarget; //Field offset: 0x10
	public AbilityGroup Ability; //Field offset: 0x18
	public IntKey<UnitType> UnitType; //Field offset: 0x20

	public TutorialTipHighlight() { }

	protected bool IsCommandPanel() { }

}

