namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("Signals/Listeners/Vector3 Signal Listener")]
public class Vector3SignalListener : SignalListener
{
	public Vector3Event OnVector3Signal; //Field offset: 0x58

	public Vector3SignalListener() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

