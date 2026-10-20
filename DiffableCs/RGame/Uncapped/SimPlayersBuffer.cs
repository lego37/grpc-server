namespace Uncapped;

public class SimPlayersBuffer : FlatBufferByteBuffer
{
	private int _version; //Field offset: 0x28
	private SimPlayers _simPlayers; //Field offset: 0x30
	private List<SimPlayer> _players; //Field offset: 0x40
	private CadenceManager _cadenceManager; //Field offset: 0x48
	private StaticGameData _staticGameData; //Field offset: 0x50
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x58
	private ServiceManager _serviceManager; //Field offset: 0x60

	public int PlayerCount
	{
		 get { } //Length: 65
	}

	public List<SimPlayer> Players
	{
		 get { } //Length: 5
	}

	public int Version
	{
		 get { } //Length: 4
	}

	public SimPlayersBuffer(int initialSize, CadenceManager cadenceManger, StaticGameData staticGameData, ClientGlobalConfigDefinition clientConfig, ServiceManager serviceManager) { }

	public SimPlayersBuffer(NativeByteArrayAllocator allocator) { }

	public int get_PlayerCount() { }

	public List<SimPlayer> get_Players() { }

	public int get_Version() { }

	public SimPlayer GetSimPlayerByArmyId(uint armyId) { }

	public SimPlayer GetSimPlayerByPlayerHandle(PlayerGameHandle playerHandle) { }

	public void Reset() { }

	public void Update(Action<SimPlayer> playerJoinedCallback) { }

}

