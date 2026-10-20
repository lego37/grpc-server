namespace Uncapped.Flatbuffers;

public struct Vec2 : IFlatbufferObject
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

	public float X
	{
		 get { } //Length: 35
	}

	public float Y
	{
		 get { } //Length: 38
	}

	public Vec2 __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<Vec2> CreateVec2(FlatBufferBuilder builder, float X, float Y) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public float get_X() { }

	public float get_Y() { }

}

