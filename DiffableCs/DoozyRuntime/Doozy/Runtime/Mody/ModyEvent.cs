namespace Doozy.Runtime.Mody;

public class ModyEvent : ModyEventBase
{
	public UnityEvent Event; //Field offset: 0x20

	public virtual bool hasCallbacks
	{
		 get { } //Length: 156
	}

	public bool hasEvents
	{
		 get { } //Length: 92
	}

	public ModyEvent() { }

	public ModyEvent(string eventName) { }

	public virtual void Execute(Signal signal = null) { }

	public virtual bool get_hasCallbacks() { }

	public bool get_hasEvents() { }

}

