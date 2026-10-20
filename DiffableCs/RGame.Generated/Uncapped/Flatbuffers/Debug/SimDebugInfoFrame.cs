namespace Uncapped.Flatbuffers.Debug;

public struct SimDebugInfoFrame : IFlatbufferObject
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

	public Nullable<DebugResourcesBuffer> DebugResources
	{
		 get { } //Length: 303
	}

	public Nullable<SimDebugData> SimDebugData
	{
		 get { } //Length: 303
	}

	public Nullable<SystemChecksums> SystemChecksum
	{
		 get { } //Length: 303
	}

	public SimDebugInfoFrame __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddDebugResources(FlatBufferBuilder builder, Offset<DebugResourcesBuffer> debugResourcesOffset) { }

	public static void AddSimDebugData(FlatBufferBuilder builder, Offset<SimDebugData> simDebugDataOffset) { }

	public static void AddSystemChecksum(FlatBufferBuilder builder, Offset<SystemChecksums> systemChecksumOffset) { }

	public static Offset<SimDebugInfoFrame> CreateSimDebugInfoFrame(FlatBufferBuilder builder, Offset<DebugResourcesBuffer> debug_resourcesOffset = null, Offset<SimDebugData> sim_debug_dataOffset = null, Offset<SystemChecksums> system_checksumOffset = null) { }

	public static Offset<SimDebugInfoFrame> EndSimDebugInfoFrame(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public Nullable<DebugResourcesBuffer> get_DebugResources() { }

	public Nullable<SimDebugData> get_SimDebugData() { }

	public Nullable<SystemChecksums> get_SystemChecksum() { }

	public static SimDebugInfoFrame GetRootAsSimDebugInfoFrame(ByteBuffer _bb) { }

	public static SimDebugInfoFrame GetRootAsSimDebugInfoFrame(ByteBuffer _bb, SimDebugInfoFrame obj) { }

	public static void StartSimDebugInfoFrame(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

