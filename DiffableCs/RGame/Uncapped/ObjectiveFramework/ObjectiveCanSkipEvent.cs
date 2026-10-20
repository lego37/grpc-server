namespace Uncapped.ObjectiveFramework;

public class ObjectiveCanSkipEvent : IExectuableMeta, IObjectiveMeta
{
	[SerializeReference]
	public IExectuableMeta[] ExecutableMetaList; //Field offset: 0x10

	public ObjectiveCanSkipEvent() { }

	public override void Execute(IObjectiveContextProvider objectiveContext, IEventOwner owner, IGameDependenciesProvider deps) { }

}

