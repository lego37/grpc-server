namespace Uncapped;

public class LocalAllianceNameCache
{
	private Simulation _simulation; //Field offset: 0x10
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x18
	private String[] _allianceNameCache; //Field offset: 0x20
	[CompilerGenerated]
	private uint <LocalAllianceIdCache>k__BackingField; //Field offset: 0x28

	public private uint LocalAllianceIdCache
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public LocalAllianceNameCache() { }

	private void ClearCache() { }

	[CompilerGenerated]
	public uint get_LocalAllianceIdCache() { }

	public void Init(Simulation simulation, GameServerIntegration gameServerIntegration) { }

	private void OnPlayerJoined(SimPlayer player) { }

	[CompilerGenerated]
	private void set_LocalAllianceIdCache(uint value) { }

	private void Simulation_GameCreated(object _, GameCreatedEventArgs _1) { }

	public bool TryGetAllianceName(uint allianceId, out string allianceName) { }

}

