namespace Uncapped;

public interface IEventOwnerComponent
{

	public void BuildLocalDataCache() { }

	public void InjectDependencies(IGameDependenciesProvider deps) { }

	public void InjectOwner() { }

}

