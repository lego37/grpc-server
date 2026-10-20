namespace Uncapped.Flatbuffers;

public struct AIDebugCommand : IFlatbufferObject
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

	public uint Cmdtype
	{
		 get { } //Length: 35
	}

	public uint Reason
	{
		 get { } //Length: 38
	}

	public uint Target
	{
		 get { } //Length: 38
	}

	public float X
	{
		 get { } //Length: 38
	}

	public float Z
	{
		 get { } //Length: 38
	}

	public AIDebugCommand __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<AIDebugCommand> CreateAIDebugCommand(FlatBufferBuilder builder, uint Cmdtype, uint Reason, float X, float Z, uint Target) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public uint get_Cmdtype() { }

	public uint get_Reason() { }

	public uint get_Target() { }

	public float get_X() { }

	public float get_Z() { }

}

