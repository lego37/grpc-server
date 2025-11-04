namespace Uncapped.Flatbuffers;

public struct BalanceOfPower : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public bool BalanceOfPowerActive
	{
		 get { } //Length: 132
	}

	public float BalanceOfPowerTimeLeft
	{
		 get { } //Length: 65
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public int HealthAsPercentageLength
	{
		 get { } //Length: 96
	}

	public int PercentageOfPowerLength
	{
		 get { } //Length: 96
	}

	public int ScoreLength
	{
		 get { } //Length: 96
	}

	public bool SuddenDeathActive
	{
		 get { } //Length: 132
	}

	public BalanceOfPower __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddBalanceOfPowerActive(FlatBufferBuilder builder, bool balanceOfPowerActive) { }

	public static void AddBalanceOfPowerTimeLeft(FlatBufferBuilder builder, float balanceOfPowerTimeLeft) { }

	public static void AddHealthAsPercentage(FlatBufferBuilder builder, VectorOffset healthAsPercentageOffset) { }

	public static void AddPercentageOfPower(FlatBufferBuilder builder, VectorOffset percentageOfPowerOffset) { }

	public static void AddScore(FlatBufferBuilder builder, VectorOffset scoreOffset) { }

	public static void AddSuddenDeathActive(FlatBufferBuilder builder, bool suddenDeathActive) { }

	public static Offset<BalanceOfPower> CreateBalanceOfPower(FlatBufferBuilder builder, float balance_of_power_time_left = 0, bool balance_of_power_active = false, bool sudden_death_active = false, VectorOffset scoreOffset = null, VectorOffset percentage_of_powerOffset = null, VectorOffset health_as_percentageOffset = null) { }

	public static VectorOffset CreateHealthAsPercentageVector(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateHealthAsPercentageVectorBlock(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateHealthAsPercentageVectorBlock(FlatBufferBuilder builder, ArraySegment<Single> data) { }

	public static VectorOffset CreateHealthAsPercentageVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreatePercentageOfPowerVector(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreatePercentageOfPowerVectorBlock(FlatBufferBuilder builder, ArraySegment<Single> data) { }

	public static VectorOffset CreatePercentageOfPowerVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreatePercentageOfPowerVectorBlock(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateScoreVector(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateScoreVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateScoreVectorBlock(FlatBufferBuilder builder, ArraySegment<Int32> data) { }

	public static VectorOffset CreateScoreVectorBlock(FlatBufferBuilder builder, Int32[] data) { }

	public static Offset<BalanceOfPower> EndBalanceOfPower(FlatBufferBuilder builder) { }

	public bool get_BalanceOfPowerActive() { }

	public float get_BalanceOfPowerTimeLeft() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_HealthAsPercentageLength() { }

	public int get_PercentageOfPowerLength() { }

	public int get_ScoreLength() { }

	public bool get_SuddenDeathActive() { }

	public Single[] GetHealthAsPercentageArray() { }

	public Span<Single> GetHealthAsPercentageBytes() { }

	public Single[] GetPercentageOfPowerArray() { }

	public Span<Single> GetPercentageOfPowerBytes() { }

	public static BalanceOfPower GetRootAsBalanceOfPower(ByteBuffer _bb) { }

	public static BalanceOfPower GetRootAsBalanceOfPower(ByteBuffer _bb, BalanceOfPower obj) { }

	public Int32[] GetScoreArray() { }

	public Span<Int32> GetScoreBytes() { }

	public float HealthAsPercentage(int j) { }

	public float PercentageOfPower(int j) { }

	public int Score(int j) { }

	public static void StartBalanceOfPower(FlatBufferBuilder builder) { }

	public static void StartHealthAsPercentageVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartPercentageOfPowerVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartScoreVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

