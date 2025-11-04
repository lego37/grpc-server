namespace Doozy.Runtime.Signals;

public class SignalReceiver : ISignalReceiver
{
	[SerializeField]
	private StreamConnection ConnectionMode; //Field offset: 0x10
	[SerializeField]
	private ProviderId SignalProviderId; //Field offset: 0x18
	[SerializeField]
	private SignalProvider ProviderReference; //Field offset: 0x30
	[SerializeField]
	private StreamId StreamId; //Field offset: 0x38
	[CompilerGenerated]
	private UnityAction<Signal> <onSignal>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private GameObject <signalSource>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private SignalStream <stream>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <isConnected>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <isDisconnecting>k__BackingField; //Field offset: 0x59

	public private override bool isConnected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool isDisconnecting
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public UnityAction<Signal> onSignal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public private override ProviderId providerId
	{
		 get { } //Length: 21
		private set { } //Length: 98
	}

	public private override SignalProvider providerReference
	{
		 get { } //Length: 5
		private set { } //Length: 82
	}

	public private GameObject signalSource
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override SignalStream stream
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override StreamConnection streamConnection
	{
		 get { } //Length: 112
		private set { } //Length: 876
	}

	public private override StreamId streamId
	{
		 get { } //Length: 5
		private set { } //Length: 82
	}

	public SignalReceiver() { }

	public override void Connect() { }

	public override void Disconnect() { }

	[CompilerGenerated]
	public override bool get_isConnected() { }

	[CompilerGenerated]
	public bool get_isDisconnecting() { }

	[CompilerGenerated]
	public UnityAction<Signal> get_onSignal() { }

	public override ProviderId get_providerId() { }

	public override SignalProvider get_providerReference() { }

	[CompilerGenerated]
	public GameObject get_signalSource() { }

	[CompilerGenerated]
	public override SignalStream get_stream() { }

	public override StreamConnection get_streamConnection() { }

	public override StreamId get_streamId() { }

	public override void OnSignal(Signal signal) { }

	public ISignalReceiver Reset() { }

	[CompilerGenerated]
	private void set_isConnected(bool value) { }

	[CompilerGenerated]
	private void set_isDisconnecting(bool value) { }

	[CompilerGenerated]
	public void set_onSignal(UnityAction<Signal> value) { }

	protected private void set_providerId(ProviderId value) { }

	protected private void set_providerReference(SignalProvider value) { }

	[CompilerGenerated]
	protected private void set_signalSource(GameObject value) { }

	[CompilerGenerated]
	private void set_stream(SignalStream value) { }

	protected private void set_streamConnection(StreamConnection value) { }

	protected private void set_streamId(StreamId value) { }

}

