namespace Uncapped.Flatbuffers.Debug;

public struct DebugResources : IFlatbufferObject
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

	public int PrimaryGathered
	{
		 get { } //Length: 35
	}

	public int PrimaryLost
	{
		 get { } //Length: 38
	}

	public int SecondaryGathered
	{
		 get { } //Length: 38
	}

	public int SecondaryLost
	{
		 get { } //Length: 38
	}

	public DebugResources __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<DebugResources> CreateDebugResources(FlatBufferBuilder builder, int PrimaryGathered, int SecondaryGathered, int PrimaryLost, int SecondaryLost) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_PrimaryGathered() { }

	public int get_PrimaryLost() { }

	public int get_SecondaryGathered() { }

	public int get_SecondaryLost() { }

}

