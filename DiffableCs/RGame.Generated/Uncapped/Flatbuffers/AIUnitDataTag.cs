namespace Uncapped.Flatbuffers;

public struct AIUnitDataTag : IFlatbufferObject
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

	public AIUnitDataTagType Datatype
	{
		 get { } //Length: 64
	}

	public uint Entitytype
	{
		 get { } //Length: 64
	}

	public AIUnitDataTag __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddDatatype(FlatBufferBuilder builder, AIUnitDataTagType datatype) { }

	public static void AddEntitytype(FlatBufferBuilder builder, uint entitytype) { }

	public static Offset<AIUnitDataTag> CreateAIUnitDataTag(FlatBufferBuilder builder, uint entitytype = 0, AIUnitDataTagType datatype = 0) { }

	public static Offset<AIUnitDataTag> EndAIUnitDataTag(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public AIUnitDataTagType get_Datatype() { }

	public uint get_Entitytype() { }

	public static AIUnitDataTag GetRootAsAIUnitDataTag(ByteBuffer _bb) { }

	public static AIUnitDataTag GetRootAsAIUnitDataTag(ByteBuffer _bb, AIUnitDataTag obj) { }

	public static void StartAIUnitDataTag(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

