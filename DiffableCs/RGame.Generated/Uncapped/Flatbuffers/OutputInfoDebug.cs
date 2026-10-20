namespace Uncapped.Flatbuffers;

public struct OutputInfoDebug : IFlatbufferObject
{
	private Struct __p; //Field offset: 0x0

	public uint ApplyTo
	{
		 get { } //Length: 35
	}

	public Arithmetic Arithmetic
	{
		 get { } //Length: 38
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public float CrispWeight
	{
		 get { } //Length: 38
	}

	public float Final
	{
		 get { } //Length: 38
	}

	public float Result
	{
		 get { } //Length: 38
	}

	public OutputInfoDebug __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<OutputInfoDebug> CreateOutputInfoDebug(FlatBufferBuilder builder, uint ApplyTo, float Result, float CrispWeight, float Final, Arithmetic Arithmetic) { }

	public uint get_ApplyTo() { }

	public Arithmetic get_Arithmetic() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public float get_CrispWeight() { }

	public float get_Final() { }

	public float get_Result() { }

}

