namespace Uncapped;

public class MatchDataManager
{
	private MatchInformation _matchInfo; //Field offset: 0x10
	private LocalPlayerInfoCache _localPlayerCache; //Field offset: 0x18
	private PlayerMatchEntry[] _players; //Field offset: 0x20
	private Simulation _simulation; //Field offset: 0x28
	private ServiceManager _serviceManager; //Field offset: 0x30

	public LocalPlayerInfoCache LocalPlayerCache
	{
		 get { } //Length: 5
	}

	public MatchInformation MatchInfo
	{
		 get { } //Length: 5
	}

	public MatchDataManager(IGameDependenciesProvider deps) { }

	private void EndOfGameResponse(EndOfGameResponse message, Error error) { }

	public LocalPlayerInfoCache get_LocalPlayerCache() { }

	public MatchInformation get_MatchInfo() { }

	public SimPlayer GetPlayer(int index) { }

	private CrashMetadata OnCrashAddGameInfo() { }

	private void OnFeatureFlagsUpdated(ValueTuple<UInt64, UInt64> flagsUpdated) { }

	private void PopulatePlayerRatings(EndOfGameResponse message) { }

	public void ResetData() { }

	public bool ShouldShowPostGameRewardFlow() { }

	private void Simulation_GameCompleted(object sender, GameCompletedEventArgs args) { }

	private void Simulation_GameCreated(object sender, GameCreatedEventArgs e) { }

	private void Simulation_OnPlayerJoined(SimPlayer player) { }

}

