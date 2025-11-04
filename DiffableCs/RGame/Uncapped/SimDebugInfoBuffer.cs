namespace Uncapped;

public class SimDebugInfoBuffer : FlatBufferByteBuffer
{
	private SimDebugInfoFrame _simDebugInfoFrame; //Field offset: 0x28
	private bool _inited; //Field offset: 0x38
	private int _sampledFrame; //Field offset: 0x3C

	public Nullable<DebugResourcesBuffer> DebugResources
	{
		 get { } //Length: 51
	}

	public bool Inited
	{
		 get { } //Length: 5
	}

	public int SampledFrame
	{
		 get { } //Length: 4
	}

	public Nullable<SimDebugData> SimDebugData
	{
		 get { } //Length: 51
	}

	public Span<UInt64> SystemChecksums
	{
		 get { } //Length: 209
	}

	public SimDebugInfoBuffer(int initialSize) { }

	public SimDebugInfoBuffer(NativeByteArrayAllocator allocator) { }

	public Nullable<DebugResourcesBuffer> get_DebugResources() { }

	public bool get_Inited() { }

	public int get_SampledFrame() { }

	public Nullable<SimDebugData> get_SimDebugData() { }

	public Span<UInt64> get_SystemChecksums() { }

	public void Update(int frame) { }

}

