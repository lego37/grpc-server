namespace Doozy.Runtime.Signals;

public abstract class BaseStreamListener : MonoBehaviour
{
	[CompilerGenerated]
	private SignalReceiver <receiver>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <isConnected>k__BackingField; //Field offset: 0x28

	public bool isConnected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SignalReceiver receiver
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	protected BaseStreamListener() { }

	public override void Connect() { }

	protected abstract void ConnectReceiver() { }

	public override void Disconnect() { }

	protected abstract void DisconnectReceiver() { }

	[CompilerGenerated]
	public bool get_isConnected() { }

	[CompilerGenerated]
	public SignalReceiver get_receiver() { }

	protected abstract void ProcessSignal(Signal signal) { }

	[CompilerGenerated]
	protected void set_isConnected(bool value) { }

	[CompilerGenerated]
	protected void set_receiver(SignalReceiver value) { }

}

