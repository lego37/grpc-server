namespace Uncapped.Flatbuffers;

public struct JoinedPlayer : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public uint Alliance
	{
		 get { } //Length: 64
	}

	public uint Army
	{
		 get { } //Length: 64
	}

	public uint BannerId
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

	public Nullable<Deck> Deck
	{
		 get { } //Length: 303
	}

	public Nullable<PlayerHandle> Handle
	{
		 get { } //Length: 303
	}

	public uint PortraitId
	{
		 get { } //Length: 64
	}

	public JoinedPlayer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddAlliance(FlatBufferBuilder builder, uint alliance) { }

	public static void AddArmy(FlatBufferBuilder builder, uint army) { }

	public static void AddBannerId(FlatBufferBuilder builder, uint bannerId) { }

	public static void AddDeck(FlatBufferBuilder builder, Offset<Deck> deckOffset) { }

	public static void AddHandle(FlatBufferBuilder builder, Offset<PlayerHandle> handleOffset) { }

	public static void AddPortraitId(FlatBufferBuilder builder, uint portraitId) { }

	public static Offset<JoinedPlayer> CreateJoinedPlayer(FlatBufferBuilder builder, Offset<PlayerHandle> handleOffset = null, uint army = 0, uint alliance = 0, Offset<Deck> deckOffset = null, uint banner_id = 0, uint portrait_id = 0) { }

	public static Offset<JoinedPlayer> EndJoinedPlayer(FlatBufferBuilder builder) { }

	public uint get_Alliance() { }

	public uint get_Army() { }

	public uint get_BannerId() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public Nullable<Deck> get_Deck() { }

	public Nullable<PlayerHandle> get_Handle() { }

	public uint get_PortraitId() { }

	public static JoinedPlayer GetRootAsJoinedPlayer(ByteBuffer _bb, JoinedPlayer obj) { }

	public static JoinedPlayer GetRootAsJoinedPlayer(ByteBuffer _bb) { }

	public static void StartJoinedPlayer(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

