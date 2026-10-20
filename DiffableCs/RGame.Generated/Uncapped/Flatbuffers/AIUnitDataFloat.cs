namespace Uncapped.Flatbuffers;

public struct AIUnitDataFloat : IFlatbufferObject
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

	public AIUnitDataFloatType Datatype
	{
		 get { } //Length: 64
	}

	public uint Entitytype
	{
		 get { } //Length: 64
	}

	public float Value
	{
		 get { } //Length: 65
	}

	public AIUnitDataFloat __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddDatatype(FlatBufferBuilder builder, AIUnitDataFloatType datatype) { }

	public static void AddEntitytype(FlatBufferBuilder builder, uint entitytype) { }

	public static void AddValue(FlatBufferBuilder builder, float value) { }

	public static Offset<AIUnitDataFloat> CreateAIUnitDataFloat(FlatBufferBuilder builder, uint entitytype = 0, AIUnitDataFloatType datatype = 0, float value = 0) { }

	public static Offset<AIUnitDataFloat> EndAIUnitDataFloat(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public AIUnitDataFloatType get_Datatype() { }

	public uint get_Entitytype() { }

	public float get_Value() { }

	public static AIUnitDataFloat GetRootAsAIUnitDataFloat(ByteBuffer _bb) { }

	public static AIUnitDataFloat GetRootAsAIUnitDataFloat(ByteBuffer _bb, AIUnitDataFloat obj) { }

	public static void StartAIUnitDataFloat(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

