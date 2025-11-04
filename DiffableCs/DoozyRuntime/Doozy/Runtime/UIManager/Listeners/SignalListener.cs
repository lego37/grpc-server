namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("Signals/Listeners/Signal Listener")]
public class SignalListener : BaseListener
{
	[SerializeField]
	protected StreamId StreamId; //Field offset: 0x38
	[CompilerGenerated]
	private SignalStream <stream>k__BackingField; //Field offset: 0x40
	public SignalEvent OnSignal; //Field offset: 0x48
	[CompilerGenerated]
	private readonly UnityAction<Signal> <signalCallback>k__BackingField; //Field offset: 0x50

	public UnityAction<Signal> signalCallback
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private SignalStream stream
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public StreamId streamId
	{
		 get { } //Length: 5
	}

	public SignalListener() { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	[CompilerGenerated]
	public UnityAction<Signal> get_signalCallback() { }

	[CompilerGenerated]
	public SignalStream get_stream() { }

	public StreamId get_streamId() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected virtual void ProcessSignal(Signal signal) { }

	[CompilerGenerated]
	private void set_stream(SignalStream value) { }

}

