namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("Signals/Listeners/Color Signal Listener")]
public class ColorSignalListener : SignalListener
{
	public ColorEvent OnColorSignal; //Field offset: 0x58

	public ColorSignalListener() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

