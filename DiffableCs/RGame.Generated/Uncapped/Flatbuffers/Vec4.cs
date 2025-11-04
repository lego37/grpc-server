namespace Uncapped.Flatbuffers;

public struct Vec4 : IFlatbufferObject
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

	public float W
	{
		 get { } //Length: 38
	}

	public float X
	{
		 get { } //Length: 35
	}

	public float Y
	{
		 get { } //Length: 38
	}

	public float Z
	{
		 get { } //Length: 38
	}

	public Vec4 __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<Vec4> CreateVec4(FlatBufferBuilder builder, float X, float Y, float Z, float W) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public float get_W() { }

	public float get_X() { }

	public float get_Y() { }

	public float get_Z() { }

}

