namespace Uncapped.ObjectiveFramework;

public class ObjectiveSkippedEvent : IExectuableMeta, IObjectiveMeta
{
	[SerializeReference]
	public IExectuableMeta[] ExecutableMetaList; //Field offset: 0x10

	public ObjectiveSkippedEvent() { }

	public override void Execute(IObjectiveContextProvider objectiveContext, IEventOwner owner, IGameDependenciesProvider deps) { }

}

