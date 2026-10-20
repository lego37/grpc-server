namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/BackButton")]
public class InputBackButtonTrigger : SignalProvider
{
	public SignalEvent OnTrigger; //Field offset: 0x68
	[CompilerGenerated]
	private SignalReceiver <receiver>k__BackingField; //Field offset: 0x70

	private SignalReceiver receiver
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public InputBackButtonTrigger() { }

	protected virtual void Awake() { }

	[CompilerGenerated]
	private SignalReceiver get_receiver() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void ProcessSignal(Signal signal) { }

	[CompilerGenerated]
	private void set_receiver(SignalReceiver value) { }

}

