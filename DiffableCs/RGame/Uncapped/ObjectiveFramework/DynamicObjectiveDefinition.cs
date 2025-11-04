namespace Uncapped.ObjectiveFramework;

[CreateAssetMenu(fileName = "DynamicObjectiveDefinition", menuName = "ObjectiveFramework/Dynamic Objective Definition", order = 1)]
[Inspectable]
public class DynamicObjectiveDefinition : ScriptableObject
{
	public CadenceRules Cadence; //Field offset: 0x18
	[SerializeReference]
	public Condition[] TriggerConditions; //Field offset: 0x20
	public ObjectiveDefinition[] Objectives; //Field offset: 0x28

	public DynamicObjectiveDefinition() { }

}

