namespace Uncapped.Collections.ComponentBuffers;

public class SimFrameCollection : IReadOnlySimFrameCollection, IDisposable
{
	private RingBuffer<SimFrameComponentBuffers> _frames; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 65
	}

	public SimFrameComponentBuffers Current
	{
		 get { } //Length: 91
	}

	public SimFrameComponentBuffers Previous
	{
		 get { } //Length: 110
	}

	private override IReadOnlySimFrameComponentBuffers Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameCollection.Current
	{
		private get { } //Length: 91
	}

	private override IReadOnlySimFrameComponentBuffers Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameCollection.Previous
	{
		private get { } //Length: 7
	}

	public SimFrameCollection(int frameCount, bool overwrite) { }

	public void DisposeFrames() { }

	public int get_Count() { }

	public SimFrameComponentBuffers get_Current() { }

	public SimFrameComponentBuffers get_Previous() { }

	public SimFrameComponentBuffers PopFrame() { }

	public void PushFrame(SimFrameComponentBuffers frame) { }

	private override void System.IDisposable.Dispose() { }

	public bool TryPopFrame(out SimFrameComponentBuffers frame) { }

	private override IReadOnlySimFrameComponentBuffers Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameCollection.get_Current() { }

	private override IReadOnlySimFrameComponentBuffers Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameCollection.get_Previous() { }

}

