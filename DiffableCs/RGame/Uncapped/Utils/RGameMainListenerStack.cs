namespace Uncapped.Utils;

public class RGameMainListenerStack : AbstractListenerStack<RGameListenerSet>
{
	private Simulation _simulation; //Field offset: 0x18
	private SignalRouter _signalRouter; //Field offset: 0x20

	public RGameMainListenerStack(Simulation sim, SignalRouter router) { }

	protected virtual bool CheckEqual(RGameListenerSet top, RGameListenerSet other) { }

	protected virtual void RegisterListeners() { }

	protected virtual void UnregisterListeners() { }

}

