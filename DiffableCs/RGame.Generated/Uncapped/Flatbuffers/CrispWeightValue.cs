namespace Uncapped.Flatbuffers;

public struct CrispWeightValue : IFlatbufferObject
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

	public CrispWeight CrispWeight
	{
		 get { } //Length: 64
	}

	public float Value
	{
		 get { } //Length: 65
	}

	public CrispWeightValue __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddCrispWeight(FlatBufferBuilder builder, CrispWeight crispWeight) { }

	public static void AddValue(FlatBufferBuilder builder, float value) { }

	public static Offset<CrispWeightValue> CreateCrispWeightValue(FlatBufferBuilder builder, CrispWeight crisp_weight = 0, float value = 0) { }

	public static Offset<CrispWeightValue> EndCrispWeightValue(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public CrispWeight get_CrispWeight() { }

	public float get_Value() { }

	public static CrispWeightValue GetRootAsCrispWeightValue(ByteBuffer _bb) { }

	public static CrispWeightValue GetRootAsCrispWeightValue(ByteBuffer _bb, CrispWeightValue obj) { }

	public static void StartCrispWeightValue(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

