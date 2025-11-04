namespace Doozy.Runtime.Reactor.Ticker;

public class RuntimeHeartbeat : Heartbeat
{

	public virtual double timeSinceStartup
	{
		 get { } //Length: 73
	}

	public RuntimeHeartbeat() { }

	public RuntimeHeartbeat(ReactionCallback onTickCallback) { }

	public virtual double get_timeSinceStartup() { }

	public virtual void RegisterToTickService() { }

	public virtual void UnregisterFromTickService() { }

}

