namespace Uncapped.Flatbuffers;

public struct TechInfo : IFlatbufferObject
{
	private Struct __p; //Field offset: 0x0

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public float FoundryResearchProgress
	{
		 get { } //Length: 38
	}

	public TechTier FoundryTier
	{
		 get { } //Length: 98
	}

	public float StarForgeResearchProgress
	{
		 get { } //Length: 38
	}

	public TechTier StarForgeTier
	{
		 get { } //Length: 102
	}

	public TechInfo __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<TechInfo> CreateTechInfo(FlatBufferBuilder builder, TechTier FoundryTier, TechTier StarForgeTier, float FoundryResearchProgress, float StarForgeResearchProgress) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public float get_FoundryResearchProgress() { }

	public TechTier get_FoundryTier() { }

	public float get_StarForgeResearchProgress() { }

	public TechTier get_StarForgeTier() { }

}

