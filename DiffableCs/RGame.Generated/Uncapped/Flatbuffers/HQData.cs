namespace Uncapped.Flatbuffers;

public struct HQData : IFlatbufferObject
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

	public bool CanBuildExpansion
	{
		 get { } //Length: 101
	}

	public bool CanCancelDelayCommand
	{
		 get { } //Length: 105
	}

	public HQData __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<HQData> CreateHQData(FlatBufferBuilder builder, bool CanBuildExpansion, bool CanCancelDelayCommand) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public bool get_CanBuildExpansion() { }

	public bool get_CanCancelDelayCommand() { }

}

