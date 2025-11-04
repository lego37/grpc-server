namespace Doozy.Runtime.Signals;

[AddComponentMenu("Signals/Signal Sender")]
public class SignalSender : MonoBehaviour
{
	public SignalPayload Payload; //Field offset: 0x20
	public bool SendOnStart; //Field offset: 0x28
	public bool SendOnEnable; //Field offset: 0x29
	public bool SendOnDisable; //Field offset: 0x2A
	public bool SendOnDestroy; //Field offset: 0x2B

	public SignalSender() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void SendSignal() { }

	protected override void Start() { }

}

