namespace Steamworks.Data;

public struct ServerInfo : IEquatable<ServerInfo>
{
	[CompilerGenerated]
	private struct <QueryRulesAsync>d__85 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Dictionary`2<String, String>> <>t__builder; //Field offset: 0x8
		public ServerInfo <>4__this; //Field offset: 0x20
		private TaskAwaiter<Dictionary`2<String, String>> <>u__1; //Field offset: 0x98

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal const uint k_unFavoriteFlagHistory = 2; //Field offset: 0x0
	internal const uint k_unFavoriteFlagNone = 0; //Field offset: 0x0
	internal const uint k_unFavoriteFlagFavorite = 1; //Field offset: 0x0
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <Ping>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private string <GameDir>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Map>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private uint <AppId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Players>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private int <MaxPlayers>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <BotPlayers>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private bool <Passworded>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <Secure>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	private uint <LastTimePlayed>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private int <Version>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <TagString>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private ulong <SteamId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private uint <AddressRaw>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private IPAddress <Address>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private int <ConnectionPort>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private int <QueryPort>k__BackingField; //Field offset: 0x6C
	private String[] _tags; //Field offset: 0x70

	public IPAddress Address
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public uint AddressRaw
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint AppId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int BotPlayers
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int ConnectionPort
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Description
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public string GameDir
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public uint LastTimePlayed
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Map
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public int MaxPlayers
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public bool Passworded
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Ping
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Players
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int QueryPort
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool Secure
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ulong SteamId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public String[] Tags
	{
		 get { } //Length: 234
	}

	public string TagString
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public int Version
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ServerInfo(uint ip, ushort cport, ushort qport, uint timeplayed) { }

	public void AddToFavourites() { }

	public void AddToHistory() { }

	public override bool Equals(ServerInfo other) { }

	internal static ServerInfo From(gameserveritem_t item) { }

	[CompilerGenerated]
	[IsReadOnly]
	public IPAddress get_Address() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_AddressRaw() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_AppId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_BotPlayers() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_ConnectionPort() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Description() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_GameDir() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_LastTimePlayed() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Map() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_MaxPlayers() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Name() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_Passworded() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Ping() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Players() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_QueryPort() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_Secure() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_SteamId() { }

	public String[] get_Tags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_TagString() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Version() { }

	public virtual int GetHashCode() { }

	[AsyncStateMachine(typeof(<QueryRulesAsync>d__85))]
	public Task<Dictionary`2<String, String>> QueryRulesAsync() { }

	public void RemoveFromFavourites() { }

	public void RemoveFromHistory() { }

	[CompilerGenerated]
	public void set_Address(IPAddress value) { }

	[CompilerGenerated]
	public void set_AddressRaw(uint value) { }

	[CompilerGenerated]
	public void set_AppId(uint value) { }

	[CompilerGenerated]
	public void set_BotPlayers(int value) { }

	[CompilerGenerated]
	public void set_ConnectionPort(int value) { }

	[CompilerGenerated]
	public void set_Description(string value) { }

	[CompilerGenerated]
	public void set_GameDir(string value) { }

	[CompilerGenerated]
	public void set_LastTimePlayed(uint value) { }

	[CompilerGenerated]
	public void set_Map(string value) { }

	[CompilerGenerated]
	public void set_MaxPlayers(int value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Passworded(bool value) { }

	[CompilerGenerated]
	public void set_Ping(int value) { }

	[CompilerGenerated]
	public void set_Players(int value) { }

	[CompilerGenerated]
	public void set_QueryPort(int value) { }

	[CompilerGenerated]
	public void set_Secure(bool value) { }

	[CompilerGenerated]
	public void set_SteamId(ulong value) { }

	[CompilerGenerated]
	public void set_TagString(string value) { }

	[CompilerGenerated]
	public void set_Version(int value) { }

}

