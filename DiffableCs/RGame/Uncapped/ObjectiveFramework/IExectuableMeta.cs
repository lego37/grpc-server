namespace Uncapped.ObjectiveFramework;

public interface IExectuableMeta : IObjectiveMeta
{

	public void Execute(IObjectiveContextProvider objectiveContext, IEventOwner owner, IGameDependenciesProvider deps) { }

}

