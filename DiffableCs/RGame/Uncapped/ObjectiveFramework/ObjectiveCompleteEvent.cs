namespace Uncapped.ObjectiveFramework;

public class ObjectiveCompleteEvent : IExectuableMeta, IObjectiveMeta
{
	[SerializeReference]
	public IExectuableMeta[] ExecutableMetaList; //Field offset: 0x10

	public ObjectiveCompleteEvent() { }

	public override void Execute(IObjectiveContextProvider objectiveContext, IEventOwner owner, IGameDependenciesProvider deps) { }

}

