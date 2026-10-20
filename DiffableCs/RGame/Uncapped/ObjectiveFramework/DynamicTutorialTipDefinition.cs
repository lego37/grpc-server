namespace Uncapped.ObjectiveFramework;

[CreateAssetMenu(fileName = "DynamicTutorialTipDefinition", menuName = "ObjectiveFramework/Dynamic Tutorial Tip Definition", order = 1)]
[Inspectable]
public class DynamicTutorialTipDefinition : ScriptableObject
{
	[SerializeReference]
	public Condition[] TriggerConditions; //Field offset: 0x18
	public ObjectiveDefinition Objectives; //Field offset: 0x20

	public DynamicTutorialTipDefinition() { }

}

