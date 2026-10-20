namespace Uncapped.Flatbuffers;

public struct AIDebugPosition : IFlatbufferObject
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

	public uint Groupid
	{
		 get { } //Length: 38
	}

	public float X
	{
		 get { } //Length: 35
	}

	public float Z
	{
		 get { } //Length: 38
	}

	public AIDebugPosition __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<AIDebugPosition> CreateAIDebugPosition(FlatBufferBuilder builder, float X, float Z, uint Groupid) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public uint get_Groupid() { }

	public float get_X() { }

	public float get_Z() { }

}

