namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("Signals/Listeners/Int Signal Listener")]
public class IntSignalListener : SignalListener
{
	public IntEvent OnIntSignal; //Field offset: 0x58

	public IntSignalListener() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

