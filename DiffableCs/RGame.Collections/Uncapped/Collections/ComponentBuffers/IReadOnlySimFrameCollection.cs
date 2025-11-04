namespace Uncapped.Collections.ComponentBuffers;

public interface IReadOnlySimFrameCollection
{

	public IReadOnlySimFrameComponentBuffers Current
	{
		 get { } //Length: 0
	}

	public IReadOnlySimFrameComponentBuffers Previous
	{
		 get { } //Length: 0
	}

	public IReadOnlySimFrameComponentBuffers get_Current() { }

	public IReadOnlySimFrameComponentBuffers get_Previous() { }

}

