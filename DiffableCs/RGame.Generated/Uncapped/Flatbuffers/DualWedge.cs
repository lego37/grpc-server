namespace Uncapped.Flatbuffers;

public struct DualWedge : IFlatbufferObject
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

	public float FromNormalAngle
	{
		 get { } //Length: 35
	}

	public float ToNormalAngle
	{
		 get { } //Length: 38
	}

	public DualWedge __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<DualWedge> CreateDualWedge(FlatBufferBuilder builder, float FromNormalAngle, float ToNormalAngle) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public float get_FromNormalAngle() { }

	public float get_ToNormalAngle() { }

}

