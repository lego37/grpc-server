namespace Uncapped.Flatbuffers;

public struct EdgeData : IFlatbufferObject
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

	public Vec2 End
	{
		 get { } //Length: 56
	}

	public Vec2 Start
	{
		 get { } //Length: 53
	}

	public EdgeData __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<EdgeData> CreateEdgeData(FlatBufferBuilder builder, float start_X, float start_Y, float end_X, float end_Y) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public Vec2 get_End() { }

	public Vec2 get_Start() { }

}

