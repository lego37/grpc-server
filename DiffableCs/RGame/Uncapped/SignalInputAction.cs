namespace Uncapped;

public class SignalInputAction
{
	public PlayerInput StreamId; //Field offset: 0x10
	public InputActionReference InputAction; //Field offset: 0x18
	private SignalStream _stream; //Field offset: 0x20

	public SignalInputAction() { }

	private void InputActionPerformed(CallbackContext _) { }

	public void Subscribe() { }

	public void Unsubscribe() { }

}

