namespace Uncapped.ObjectiveFramework;

public class ObjectiveStartEvent : IExectuableMeta, IObjectiveMeta
{
	[SerializeReference]
	public IExectuableMeta[] ExecutableMetaList; //Field offset: 0x10

	public ObjectiveStartEvent() { }

	public override void Execute(IObjectiveContextProvider objectiveContext, IEventOwner owner, IGameDependenciesProvider deps) { }

}

