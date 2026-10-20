namespace Uncapped.Flatbuffers;

public struct PlayerHandle : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public uint AiProfileId
	{
		 get { } //Length: 64
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public string FilterName
	{
		 get { } //Length: 120
	}

	public bool IsAliased
	{
		 get { } //Length: 132
	}

	public string Name
	{
		 get { } //Length: 120
	}

	public long PlayerNameLocKeyId
	{
		 get { } //Length: 64
	}

	public ulong SteamId
	{
		 get { } //Length: 64
	}

	public PlayerHandle __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddAiProfileId(FlatBufferBuilder builder, uint aiProfileId) { }

	public static void AddFilterName(FlatBufferBuilder builder, StringOffset filterNameOffset) { }

	public static void AddIsAliased(FlatBufferBuilder builder, bool isAliased) { }

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset) { }

	public static void AddPlayerNameLocKeyId(FlatBufferBuilder builder, long playerNameLocKeyId) { }

	public static void AddSteamId(FlatBufferBuilder builder, ulong steamId) { }

	public static Offset<PlayerHandle> CreatePlayerHandle(FlatBufferBuilder builder, ulong steam_id = 0, bool is_aliased = false, StringOffset nameOffset = null, uint ai_profile_id = 0, long player_name_loc_key_id = 0, StringOffset filter_nameOffset = null) { }

	public static Offset<PlayerHandle> EndPlayerHandle(FlatBufferBuilder builder) { }

	public uint get_AiProfileId() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public string get_FilterName() { }

	public bool get_IsAliased() { }

	public string get_Name() { }

	public long get_PlayerNameLocKeyId() { }

	public ulong get_SteamId() { }

	public Byte[] GetFilterNameArray() { }

	public Span<Byte> GetFilterNameBytes() { }

	public Byte[] GetNameArray() { }

	public Span<Byte> GetNameBytes() { }

	public static PlayerHandle GetRootAsPlayerHandle(ByteBuffer _bb, PlayerHandle obj) { }

	public static PlayerHandle GetRootAsPlayerHandle(ByteBuffer _bb) { }

	public static void StartPlayerHandle(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

