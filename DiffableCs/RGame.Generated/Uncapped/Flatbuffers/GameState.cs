namespace Uncapped.Flatbuffers;

public struct GameState : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public uint ArmyConcededFlag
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

	public bool GameComplete
	{
		 get { } //Length: 132
	}

	public ulong GameOverChecksum
	{
		 get { } //Length: 64
	}

	public int GameOverFrame
	{
		 get { } //Length: 64
	}

	public uint WinningAlliance
	{
		 get { } //Length: 64
	}

	public GameState __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddArmyConcededFlag(FlatBufferBuilder builder, uint armyConcededFlag) { }

	public static void AddGameComplete(FlatBufferBuilder builder, bool gameComplete) { }

	public static void AddGameOverChecksum(FlatBufferBuilder builder, ulong gameOverChecksum) { }

	public static void AddGameOverFrame(FlatBufferBuilder builder, int gameOverFrame) { }

	public static void AddWinningAlliance(FlatBufferBuilder builder, uint winningAlliance) { }

	public static Offset<GameState> CreateGameState(FlatBufferBuilder builder, bool game_complete = false, int game_over_frame = 0, uint winning_alliance = 0, uint army_conceded_flag = 0, ulong game_over_checksum = 0) { }

	public static Offset<GameState> EndGameState(FlatBufferBuilder builder) { }

	public uint get_ArmyConcededFlag() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public bool get_GameComplete() { }

	public ulong get_GameOverChecksum() { }

	public int get_GameOverFrame() { }

	public uint get_WinningAlliance() { }

	public static GameState GetRootAsGameState(ByteBuffer _bb, GameState obj) { }

	public static GameState GetRootAsGameState(ByteBuffer _bb) { }

	public static void StartGameState(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

