namespace Uncapped.Flatbuffers;

public struct SimPlayers : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public int PlayersLength
	{
		 get { } //Length: 96
	}

	public int Version
	{
		 get { } //Length: 64
	}

	public SimPlayers __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddPlayers(FlatBufferBuilder builder, VectorOffset playersOffset) { }

	public static void AddVersion(FlatBufferBuilder builder, int version) { }

	public static VectorOffset CreatePlayersVector(FlatBufferBuilder builder, Offset<JoinedPlayer>[] data) { }

	public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<JoinedPlayer>> data) { }

	public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, Offset<JoinedPlayer>[] data) { }

	public static Offset<SimPlayers> CreateSimPlayers(FlatBufferBuilder builder, int version = 0, VectorOffset playersOffset = null) { }

	public static Offset<SimPlayers> EndSimPlayers(FlatBufferBuilder builder) { }

	public static void FinishSimPlayersBuffer(FlatBufferBuilder builder, Offset<SimPlayers> offset) { }

	public static void FinishSizePrefixedSimPlayersBuffer(FlatBufferBuilder builder, Offset<SimPlayers> offset) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_PlayersLength() { }

	public int get_Version() { }

	public static SimPlayers GetRootAsSimPlayers(ByteBuffer _bb, SimPlayers obj) { }

	public static SimPlayers GetRootAsSimPlayers(ByteBuffer _bb) { }

	public Nullable<JoinedPlayer> Players(int j) { }

	public static void StartPlayersVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartSimPlayers(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

