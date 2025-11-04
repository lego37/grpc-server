namespace Uncapped;

public class UncappedSteamManager : MonoBehaviour, ISteamManager, IInjectGameDependencies, ICreateHandler, IInitializeHandler, IReleaseHandler
{
	private Simulation _simulation; //Field offset: 0x20
	private UncappedSteamFriends _steamFriends; //Field offset: 0x28
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x30

	private override UncappedSteamFriends Uncapped.ISteamManager.SteamFriends
	{
		private get { } //Length: 5
	}

	public UncappedSteamManager() { }

	private void OnGameCreated(object sender, GameCreatedEventArgs e) { }

	private void OnSimulationShutdown(object sender, SimulationShutdownEventArgs e) { }

	private void OnSteamDefinitionsUpdated(SteamDefinitionsUpdatedSignal _) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override UncappedSteamFriends Uncapped.ISteamManager.get_SteamFriends() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private void UpdateSteamInventoryCBTOnlyFlag() { }

}

