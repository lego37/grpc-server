namespace Uncapped.Flatbuffers;

public struct Rect : IFlatbufferObject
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

	public Vec2 Max
	{
		 get { } //Length: 56
	}

	public Vec2 Min
	{
		 get { } //Length: 53
	}

	public Rect __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<Rect> CreateRect(FlatBufferBuilder builder, float min_X, float min_Y, float max_X, float max_Y) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public Vec2 get_Max() { }

	public Vec2 get_Min() { }

}

