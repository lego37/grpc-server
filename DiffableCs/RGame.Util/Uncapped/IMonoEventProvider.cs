namespace Uncapped;

public interface IMonoEventProvider
{

	public Action OnDestoryEvent
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Action OnDisableEvent
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Action get_OnDestoryEvent() { }

	public Action get_OnDisableEvent() { }

	public void set_OnDestoryEvent(Action value) { }

	public void set_OnDisableEvent(Action value) { }

}

