namespace Uncapped.Flatbuffers.Debug;

public struct Color : IFlatbufferObject
{
	private Struct __p; //Field offset: 0x0

	public byte A
	{
		 get { } //Length: 102
	}

	public byte B
	{
		 get { } //Length: 102
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public byte G
	{
		 get { } //Length: 102
	}

	public byte R
	{
		 get { } //Length: 98
	}

	public Color __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<Color> CreateColor(FlatBufferBuilder builder, byte R, byte G, byte B, byte A) { }

	public byte get_A() { }

	public byte get_B() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public byte get_G() { }

	public byte get_R() { }

}

