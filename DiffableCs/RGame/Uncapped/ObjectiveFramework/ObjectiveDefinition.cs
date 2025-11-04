namespace Uncapped.ObjectiveFramework;

[CreateAssetMenu(fileName = "ObjectiveDefinition", menuName = "ObjectiveFramework/Objective Definition", order = 1)]
[Inspectable]
public class ObjectiveDefinition : ScriptableObject
{
	public LocalizedString Title; //Field offset: 0x18
	public LocalizedString Description; //Field offset: 0x20
	public ObjectiveDefinition Dependency; //Field offset: 0x28
	public ObjectiveDefinition SkipIfObjectiveComplete; //Field offset: 0x30
	public bool CleanUpTaskHistory_OnEnter; //Field offset: 0x38
	public bool ShouldShowPointer; //Field offset: 0x39
	[SerializeReference]
	public IObjectiveMeta[] MetaDataArray; //Field offset: 0x40
	[SerializeReference]
	public Condition[] Conditions; //Field offset: 0x48

	public ObjectiveDefinition() { }

}

