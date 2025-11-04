namespace Uncapped.ObjectiveFramework;

public class ObjectiveOnActivateEvent : IExectuableMeta, IObjectiveMeta
{
	[SerializeReference]
	public IExectuableMeta[] ExecutableMetaList; //Field offset: 0x10

	public ObjectiveOnActivateEvent() { }

	public override void Execute(IObjectiveContextProvider objectiveContext, IEventOwner owner, IGameDependenciesProvider deps) { }

}

