namespace Uncapped.Flatbuffers;

public struct TechTrack : IFlatbufferObject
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

	public TechTier FoundryTier
	{
		 get { } //Length: 129
	}

	public TechTier StarForgeTier
	{
		 get { } //Length: 129
	}

	public TechTrack __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddArmyId(FlatBufferBuilder builder, uint armyId) { }

	public static void AddFoundryTier(FlatBufferBuilder builder, TechTier foundryTier) { }

	public static void AddStarForgeTier(FlatBufferBuilder builder, TechTier starForgeTier) { }

	public static Offset<TechTrack> CreateTechTrack(FlatBufferBuilder builder, uint army_id = 0, TechTier foundry_tier = 0, TechTier star_forge_tier = 0) { }

	public static Offset<TechTrack> EndTechTrack(FlatBufferBuilder builder) { }

	public uint get_ArmyId() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public TechTier get_FoundryTier() { }

	public TechTier get_StarForgeTier() { }

	public static TechTrack GetRootAsTechTrack(ByteBuffer _bb) { }

	public static TechTrack GetRootAsTechTrack(ByteBuffer _bb, TechTrack obj) { }

	public static void StartTechTrack(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

