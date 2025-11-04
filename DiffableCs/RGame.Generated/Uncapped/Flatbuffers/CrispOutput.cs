namespace Uncapped.Flatbuffers;

public struct CrispOutput : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public uint ApplyTo
	{
		 get { } //Length: 64
	}

	public Arithmetic Arithmetic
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

	public float CrispWeight
	{
		 get { } //Length: 65
	}

	public CrispOutput __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddApplyTo(FlatBufferBuilder builder, uint applyTo) { }

	public static void AddArithmetic(FlatBufferBuilder builder, Arithmetic arithmetic) { }

	public static void AddCrispWeight(FlatBufferBuilder builder, float crispWeight) { }

	public static Offset<CrispOutput> CreateCrispOutput(FlatBufferBuilder builder, float crisp_weight = 0, uint apply_to = 0, Arithmetic arithmetic = 0) { }

	public static Offset<CrispOutput> EndCrispOutput(FlatBufferBuilder builder) { }

	public uint get_ApplyTo() { }

	public Arithmetic get_Arithmetic() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public float get_CrispWeight() { }

	public static CrispOutput GetRootAsCrispOutput(ByteBuffer _bb) { }

	public static CrispOutput GetRootAsCrispOutput(ByteBuffer _bb, CrispOutput obj) { }

	public static void StartCrispOutput(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

