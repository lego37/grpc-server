namespace Uncapped;

public class SimFrameComponentBuffersPool
{
	public const int InitialFramePoolCapacity = 5; //Field offset: 0x0
	private object _poolLock; //Field offset: 0x10
	private Stack<SimFrameComponentBuffers> _framePool; //Field offset: 0x18
	private int _sizeHint; //Field offset: 0x20

	public SimFrameComponentBuffersPool() { }

	public void DisposeFrames() { }

	public SimFrameComponentBuffers GetFrame() { }

	public void Initialize(int frameSize) { }

	public void ReturnFrame(SimFrameComponentBuffers frame) { }

}

