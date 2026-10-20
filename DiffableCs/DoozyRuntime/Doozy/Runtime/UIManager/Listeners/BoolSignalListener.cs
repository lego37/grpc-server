namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("Signals/Listeners/Bool Signal Listener")]
public class BoolSignalListener : SignalListener
{
	public BoolEvent OnBoolSignal; //Field offset: 0x58

	public BoolSignalListener() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

