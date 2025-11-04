namespace Uncapped.Flatbuffers;

public struct ConvexCorner : IFlatbufferObject
{
	private Struct __p; //Field offset: 0x0

	public Vec2 Apex
	{
		 get { } //Length: 53
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public DualWedge DualWedge
	{
		 get { } //Length: 56
	}

	public ConvexCorner __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<ConvexCorner> CreateConvexCorner(FlatBufferBuilder builder, float apex_X, float apex_Y, float dual_wedge_FromNormalAngle, float dual_wedge_ToNormalAngle) { }

	public Vec2 get_Apex() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public DualWedge get_DualWedge() { }

}

