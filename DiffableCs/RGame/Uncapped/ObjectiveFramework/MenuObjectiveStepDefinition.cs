namespace Uncapped.ObjectiveFramework;

[CreateAssetMenu(fileName = "MenuObjectiveStepDefinition", menuName = "ObjectiveFramework/Menu Step Definition", order = 1)]
[Inspectable]
public class MenuObjectiveStepDefinition : ScriptableObject
{
	public ShowUIObject Highlighter; //Field offset: 0x18
	public LocalizedString Text; //Field offset: 0x20

	public MenuObjectiveStepDefinition() { }

}

