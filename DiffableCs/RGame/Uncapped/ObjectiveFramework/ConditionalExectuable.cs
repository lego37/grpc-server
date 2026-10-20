namespace Uncapped.ObjectiveFramework;

public class ConditionalExectuable : IObjectiveMeta
{
	[Tooltip("Create and assign an ID scriptable object if this objective meta should only trigger once.")]
	public ObjectiveMetaID MetaID; //Field offset: 0x10
	[SerializeReference]
	public IExectuableMeta[] ExecutableMetaList; //Field offset: 0x18
	[SerializeReference]
	public Condition[] Conditions; //Field offset: 0x20

	public ConditionalExectuable() { }

}

