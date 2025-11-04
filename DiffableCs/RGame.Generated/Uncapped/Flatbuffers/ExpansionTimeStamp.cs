namespace Uncapped.Flatbuffers;

public struct ExpansionTimeStamp : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public uint ArmyId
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

	public int Frame
	{
		 get { } //Length: 64
	}

	public int Order
	{
		 get { } //Length: 64
	}

	public ExpansionTimeStamp __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddArmyId(FlatBufferBuilder builder, uint armyId) { }

	public static void AddFrame(FlatBufferBuilder builder, int frame) { }

	public static void AddOrder(FlatBufferBuilder builder, int order) { }

	public static Offset<ExpansionTimeStamp> CreateExpansionTimeStamp(FlatBufferBuilder builder, uint army_id = 0, int order = 0, int frame = 0) { }

	public static Offset<ExpansionTimeStamp> EndExpansionTimeStamp(FlatBufferBuilder builder) { }

	public uint get_ArmyId() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_Frame() { }

	public int get_Order() { }

	public static ExpansionTimeStamp GetRootAsExpansionTimeStamp(ByteBuffer _bb) { }

	public static ExpansionTimeStamp GetRootAsExpansionTimeStamp(ByteBuffer _bb, ExpansionTimeStamp obj) { }

	public static void StartExpansionTimeStamp(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

