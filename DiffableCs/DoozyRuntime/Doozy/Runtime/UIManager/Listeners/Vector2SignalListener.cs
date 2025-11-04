namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("Signals/Listeners/Vector2 Signal Listener")]
public class Vector2SignalListener : SignalListener
{
	public Vector2Event OnVector2Signal; //Field offset: 0x58

	public Vector2SignalListener() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

