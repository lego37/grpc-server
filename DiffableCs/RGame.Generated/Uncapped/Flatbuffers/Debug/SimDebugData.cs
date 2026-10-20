namespace Uncapped.Flatbuffers.Debug;

public struct SimDebugData : IFlatbufferObject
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

	public int EnableAllControlLength
	{
		 get { } //Length: 96
	}

	public bool EnableDamage
	{
		 get { } //Length: 132
	}

	public bool EnableFogOfWar
	{
		 get { } //Length: 132
	}

	public SimDebugData __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddEnableAllControl(FlatBufferBuilder builder, VectorOffset enableAllControlOffset) { }

	public static void AddEnableDamage(FlatBufferBuilder builder, bool enableDamage) { }

	public static void AddEnableFogOfWar(FlatBufferBuilder builder, bool enableFogOfWar) { }

	public static VectorOffset CreateEnableAllControlVector(FlatBufferBuilder builder, Boolean[] data) { }

	public static VectorOffset CreateEnableAllControlVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEnableAllControlVectorBlock(FlatBufferBuilder builder, ArraySegment<Boolean> data) { }

	public static VectorOffset CreateEnableAllControlVectorBlock(FlatBufferBuilder builder, Boolean[] data) { }

	public static Offset<SimDebugData> CreateSimDebugData(FlatBufferBuilder builder, VectorOffset enable_all_controlOffset = null, bool enable_damage = false, bool enable_fog_of_war = false) { }

	public bool EnableAllControl(int j) { }

	public static Offset<SimDebugData> EndSimDebugData(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EnableAllControlLength() { }

	public bool get_EnableDamage() { }

	public bool get_EnableFogOfWar() { }

	public Boolean[] GetEnableAllControlArray() { }

	public Span<Boolean> GetEnableAllControlBytes() { }

	public static SimDebugData GetRootAsSimDebugData(ByteBuffer _bb, SimDebugData obj) { }

	public static SimDebugData GetRootAsSimDebugData(ByteBuffer _bb) { }

	public static void StartEnableAllControlVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartSimDebugData(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

