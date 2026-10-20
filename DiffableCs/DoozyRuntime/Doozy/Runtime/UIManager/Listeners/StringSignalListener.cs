namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("Signals/Listeners/String Signal Listener")]
public class StringSignalListener : SignalListener
{
	public StringEvent OnStringSignal; //Field offset: 0x58

	public StringSignalListener() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

