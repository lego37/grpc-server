namespace Uncapped.Flatbuffers;

public struct UnitTrack : IFlatbufferObject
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

	public int Count
	{
		 get { } //Length: 64
	}

	public uint Type
	{
		 get { } //Length: 64
	}

	public UnitTrack __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddArmyId(FlatBufferBuilder builder, uint armyId) { }

	public static void AddCount(FlatBufferBuilder builder, int count) { }

	public static void AddType(FlatBufferBuilder builder, uint type) { }

	public static Offset<UnitTrack> CreateUnitTrack(FlatBufferBuilder builder, uint army_id = 0, uint type = 0, int count = 0) { }

	public static Offset<UnitTrack> EndUnitTrack(FlatBufferBuilder builder) { }

	public uint get_ArmyId() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_Count() { }

	public uint get_Type() { }

	public static UnitTrack GetRootAsUnitTrack(ByteBuffer _bb) { }

	public static UnitTrack GetRootAsUnitTrack(ByteBuffer _bb, UnitTrack obj) { }

	public static void StartUnitTrack(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

