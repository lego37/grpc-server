namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("Signals/Listeners/Float Signal Listener")]
public class FloatSignalListener : SignalListener
{
	public FloatEvent OnFloatSignal; //Field offset: 0x58

	public FloatSignalListener() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

