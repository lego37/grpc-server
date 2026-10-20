namespace Uncapped.Flatbuffers.Debug;

public struct DrawingStateObject : IFlatbufferObject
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

	public bool IsClearing
	{
		 get { } //Length: 132
	}

	public float LineWidth
	{
		 get { } //Length: 65
	}

	public DrawingStateObject __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddIsClearing(FlatBufferBuilder builder, bool isClearing) { }

	public static void AddLineWidth(FlatBufferBuilder builder, float lineWidth) { }

	public static Offset<DrawingStateObject> CreateDrawingStateObject(FlatBufferBuilder builder, bool is_clearing = false, float line_width = 0) { }

	public static Offset<DrawingStateObject> EndDrawingStateObject(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public bool get_IsClearing() { }

	public float get_LineWidth() { }

	public static DrawingStateObject GetRootAsDrawingStateObject(ByteBuffer _bb) { }

	public static DrawingStateObject GetRootAsDrawingStateObject(ByteBuffer _bb, DrawingStateObject obj) { }

	public static void StartDrawingStateObject(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

