namespace Uncapped.Flatbuffers;

public struct TechTimeStamp : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public uint ArmyId
	{
		 get { } //Length: 64
	}

	public TechBuilding Building
	{
		 get { } //Length: 129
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

	public TechTier Tier
	{
		 get { } //Length: 129
	}

	public TechTimeStamp __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddArmyId(FlatBufferBuilder builder, uint armyId) { }

	public static void AddBuilding(FlatBufferBuilder builder, TechBuilding building) { }

	public static void AddFrame(FlatBufferBuilder builder, int frame) { }

	public static void AddTier(FlatBufferBuilder builder, TechTier tier) { }

	public static Offset<TechTimeStamp> CreateTechTimeStamp(FlatBufferBuilder builder, uint army_id = 0, TechBuilding building = 0, TechTier tier = 0, int frame = 0) { }

	public static Offset<TechTimeStamp> EndTechTimeStamp(FlatBufferBuilder builder) { }

	public uint get_ArmyId() { }

	public TechBuilding get_Building() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_Frame() { }

	public TechTier get_Tier() { }

	public static TechTimeStamp GetRootAsTechTimeStamp(ByteBuffer _bb, TechTimeStamp obj) { }

	public static TechTimeStamp GetRootAsTechTimeStamp(ByteBuffer _bb) { }

	public static void StartTechTimeStamp(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

