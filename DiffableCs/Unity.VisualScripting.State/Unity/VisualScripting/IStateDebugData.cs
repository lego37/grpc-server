namespace Unity.VisualScripting;

public interface IStateDebugData : IGraphElementDebugData
{

	public int lastEnterFrame
	{
		 get { } //Length: 0
	}

	public float lastExitTime
	{
		 get { } //Length: 0
	}

	public int get_lastEnterFrame() { }

	public float get_lastExitTime() { }

}

