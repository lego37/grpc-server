namespace Doozy.Runtime.UIManager.Listeners.Internal;

public abstract class BaseListener : BaseStreamListener
{
	public ModyEvent Callback; //Field offset: 0x30

	protected BaseListener() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

