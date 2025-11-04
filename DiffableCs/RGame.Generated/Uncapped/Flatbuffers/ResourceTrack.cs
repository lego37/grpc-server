namespace Uncapped.Flatbuffers;

public struct ResourceTrack : IFlatbufferObject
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

	public float Primary
	{
		 get { } //Length: 65
	}

	public float Secondary
	{
		 get { } //Length: 65
	}

	public ResourceTrack __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddArmyId(FlatBufferBuilder builder, uint armyId) { }

	public static void AddPrimary(FlatBufferBuilder builder, float primary) { }

	public static void AddSecondary(FlatBufferBuilder builder, float secondary) { }

	public static Offset<ResourceTrack> CreateResourceTrack(FlatBufferBuilder builder, uint army_id = 0, float primary = 0, float secondary = 0) { }

	public static Offset<ResourceTrack> EndResourceTrack(FlatBufferBuilder builder) { }

	public uint get_ArmyId() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public float get_Primary() { }

	public float get_Secondary() { }

	public static ResourceTrack GetRootAsResourceTrack(ByteBuffer _bb) { }

	public static ResourceTrack GetRootAsResourceTrack(ByteBuffer _bb, ResourceTrack obj) { }

	public static void StartResourceTrack(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

