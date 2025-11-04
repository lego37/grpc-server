namespace Uncapped.Flatbuffers;

public struct SimCommand : IFlatbufferObject
{
	private Struct __p; //Field offset: 0x0

	public uint AbilityId
	{
		 get { } //Length: 35
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public Vec3 Position
	{
		 get { } //Length: 56
	}

	public uint Target
	{
		 get { } //Length: 38
	}

	public SimCommand __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<SimCommand> CreateSimCommand(FlatBufferBuilder builder, uint AbilityId, float position_X, float position_Y, float position_Z, uint Target) { }

	public uint get_AbilityId() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public Vec3 get_Position() { }

	public uint get_Target() { }

}

