namespace Unity.VisualScripting;

public interface IStateTransitionDebugData : IGraphElementDebugData
{

	public int lastBranchFrame
	{
		 get { } //Length: 0
	}

	public float lastBranchTime
	{
		 get { } //Length: 0
	}

	public int get_lastBranchFrame() { }

	public float get_lastBranchTime() { }

}

