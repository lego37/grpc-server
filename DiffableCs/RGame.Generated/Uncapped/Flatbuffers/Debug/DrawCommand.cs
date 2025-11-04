namespace Uncapped.Flatbuffers.Debug;

public struct DrawCommand : IFlatbufferObject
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

	public Nullable<Color> Color
	{
		 get { } //Length: 266
	}

	public float Duration
	{
		 get { } //Length: 65
	}

	public int PayloadLength
	{
		 get { } //Length: 96
	}

	public ShapeType ShapeType
	{
		 get { } //Length: 129
	}

	public string Text
	{
		 get { } //Length: 120
	}

	public DrawCommand __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddColor(FlatBufferBuilder builder, Offset<Color> colorOffset) { }

	public static void AddDuration(FlatBufferBuilder builder, float duration) { }

	public static void AddPayload(FlatBufferBuilder builder, VectorOffset payloadOffset) { }

	public static void AddShapeType(FlatBufferBuilder builder, ShapeType shapeType) { }

	public static void AddText(FlatBufferBuilder builder, StringOffset textOffset) { }

	public static VectorOffset CreatePayloadVector(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreatePayloadVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreatePayloadVectorBlock(FlatBufferBuilder builder, ArraySegment<Single> data) { }

	public static VectorOffset CreatePayloadVectorBlock(FlatBufferBuilder builder, Single[] data) { }

	public static Offset<DrawCommand> EndDrawCommand(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public Nullable<Color> get_Color() { }

	public float get_Duration() { }

	public int get_PayloadLength() { }

	public ShapeType get_ShapeType() { }

	public string get_Text() { }

	public Single[] GetPayloadArray() { }

	public Span<Single> GetPayloadBytes() { }

	public static DrawCommand GetRootAsDrawCommand(ByteBuffer _bb, DrawCommand obj) { }

	public static DrawCommand GetRootAsDrawCommand(ByteBuffer _bb) { }

	public Byte[] GetTextArray() { }

	public Span<Byte> GetTextBytes() { }

	public float Payload(int j) { }

	public static void StartDrawCommand(FlatBufferBuilder builder) { }

	public static void StartPayloadVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

