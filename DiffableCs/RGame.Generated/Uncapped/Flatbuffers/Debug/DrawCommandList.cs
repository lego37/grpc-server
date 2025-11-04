namespace Uncapped.Flatbuffers.Debug;

public struct DrawCommandList : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public int CommandsLength
	{
		 get { } //Length: 96
	}

	public Nullable<DrawingStateObject> State
	{
		 get { } //Length: 303
	}

	public DrawCommandList __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddCommands(FlatBufferBuilder builder, VectorOffset commandsOffset) { }

	public static void AddState(FlatBufferBuilder builder, Offset<DrawingStateObject> stateOffset) { }

	public Nullable<DrawCommand> Commands(int j) { }

	public static VectorOffset CreateCommandsVector(FlatBufferBuilder builder, Offset<DrawCommand>[] data) { }

	public static VectorOffset CreateCommandsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateCommandsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<DrawCommand>> data) { }

	public static VectorOffset CreateCommandsVectorBlock(FlatBufferBuilder builder, Offset<DrawCommand>[] data) { }

	public static Offset<DrawCommandList> CreateDrawCommandList(FlatBufferBuilder builder, Offset<DrawingStateObject> stateOffset = null, VectorOffset commandsOffset = null) { }

	public static Offset<DrawCommandList> EndDrawCommandList(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_CommandsLength() { }

	public Nullable<DrawingStateObject> get_State() { }

	public static DrawCommandList GetRootAsDrawCommandList(ByteBuffer _bb, DrawCommandList obj) { }

	public static DrawCommandList GetRootAsDrawCommandList(ByteBuffer _bb) { }

	public static void StartCommandsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartDrawCommandList(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

