namespace Uncapped.Flatbuffers;

public struct RegularGridData : IFlatbufferObject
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

	public uint CellCountX
	{
		 get { } //Length: 38
	}

	public uint CellCountY
	{
		 get { } //Length: 38
	}

	public float CellSize
	{
		 get { } //Length: 35
	}

	public RegularGridData __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<RegularGridData> CreateRegularGridData(FlatBufferBuilder builder, float CellSize, uint CellCountX, uint CellCountY) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public uint get_CellCountX() { }

	public uint get_CellCountY() { }

	public float get_CellSize() { }

}

