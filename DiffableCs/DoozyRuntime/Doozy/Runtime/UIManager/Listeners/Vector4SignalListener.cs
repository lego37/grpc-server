namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("Signals/Listeners/Vector4 Signal Listener")]
public class Vector4SignalListener : SignalListener
{
	public Vector4Event OnVector4Signal; //Field offset: 0x58

	public Vector4SignalListener() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

