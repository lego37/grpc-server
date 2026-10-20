namespace Uncapped.ObjectiveFramework;

[CreateAssetMenu(fileName = "DynamicTutorialTipGroupDefinition", menuName = "ObjectiveFramework/Dynamic Tutorial Tip Group", order = 1)]
[Inspectable]
public class DynamicTutorialTipGroupDefinition : ScriptableObject
{
	[SerializeReference]
	public Condition[] TriggerConditions; //Field offset: 0x18
	[SerializeReference]
	public DynamicTutorialTipDefinition[] TutorialTips; //Field offset: 0x20
	[SerializeReference]
	public Condition[] CompletionCondition; //Field offset: 0x28

	public DynamicTutorialTipGroupDefinition() { }

}

