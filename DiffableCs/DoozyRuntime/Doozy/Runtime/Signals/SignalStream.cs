namespace Doozy.Runtime.Signals;

public class SignalStream
{
	public const string k_None = "None"; //Field offset: 0x0
	public const string k_DefaultCategory = "None"; //Field offset: 0x0
	public const string k_DefaultName = "None"; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Guid <key>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <category>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <signalsCounter>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly List<ISignalReceiver> <receivers>k__BackingField; //Field offset: 0x38
	public UnityAction<ISignalReceiver> OnReceiverConnected; //Field offset: 0x40
	public UnityAction<ISignalReceiver> OnReceiverDisconnected; //Field offset: 0x48
	[CompilerGenerated]
	private Signal <previousSignal>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Signal <currentSignal>k__BackingField; //Field offset: 0x58
	public UnityAction<Signal> OnSignal; //Field offset: 0x60
	[CompilerGenerated]
	private SignalProvider <signalProvider>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private string <infoMessage>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly HashSet<ISignalReceiver> <sendTempList>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly HashSet<ISignalReceiver> <disconnectTempList>k__BackingField; //Field offset: 0x80

	public private string category
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Signal currentSignal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	private HashSet<ISignalReceiver> disconnectTempList
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	public bool hasProvider
	{
		 get { } //Length: 202
	}

	public string infoMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public Guid key
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public private string name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Signal previousSignal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public List<ISignalReceiver> receivers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int receiversCount
	{
		 get { } //Length: 65
	}

	private HashSet<ISignalReceiver> sendTempList
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public SignalProvider signalProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public private int signalsCounter
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal SignalStream(Guid streamKey) { }

	public override void ClearCallbacks() { }

	public override void Close() { }

	public override SignalStream ConnectReceiver(ISignalReceiver receiver) { }

	public override void DisconnectAllReceivers() { }

	public override void DisconnectReceiver(ISignalReceiver receiver) { }

	public static SignalStream Get(Guid streamKey) { }

	public static SignalStream Get() { }

	public static SignalStream Get(string streamCategory, string streamName) { }

	[CompilerGenerated]
	public string get_category() { }

	[CompilerGenerated]
	public Signal get_currentSignal() { }

	[CompilerGenerated]
	private HashSet<ISignalReceiver> get_disconnectTempList() { }

	public bool get_hasProvider() { }

	[CompilerGenerated]
	public string get_infoMessage() { }

	[CompilerGenerated]
	public Guid get_key() { }

	[CompilerGenerated]
	public string get_name() { }

	[CompilerGenerated]
	public Signal get_previousSignal() { }

	[CompilerGenerated]
	public List<ISignalReceiver> get_receivers() { }

	public int get_receiversCount() { }

	[CompilerGenerated]
	private HashSet<ISignalReceiver> get_sendTempList() { }

	[CompilerGenerated]
	public SignalProvider get_signalProvider() { }

	[CompilerGenerated]
	public int get_signalsCounter() { }

	private bool InternalSendSignal(T signalValue, GameObject signalSource, SignalProvider provider, object signalSender, string message = "") { }

	private bool InternalSendSignal(GameObject signalSource, SignalProvider provider, object signalSender, string message = "") { }

	private bool Send(Signal signal) { }

	public override bool SendSignal(T signalValue, string message = "") { }

	public override bool SendSignal(T signalValue, SignalProvider provider, string message = "") { }

	public override bool SendSignal(GameObject signalSource, SignalProvider provider, object signalSender, string message = "") { }

	public override bool SendSignal(T signalValue, object signalSender, string message = "") { }

	public override bool SendSignal(T signalValue, GameObject signalSource, SignalProvider provider, object signalSender, string message = "") { }

	public override bool SendSignal(T signalValue, GameObject signalSource, string message = "") { }

	public override bool SendSignal(object signalSender, string message = "") { }

	public override bool SendSignal(string message = "") { }

	public override bool SendSignal(GameObject signalSource, string message = "") { }

	public override bool SendSignal(SignalProvider provider, string message = "") { }

	[CompilerGenerated]
	private void set_category(string value) { }

	[CompilerGenerated]
	protected void set_currentSignal(Signal value) { }

	[CompilerGenerated]
	protected void set_infoMessage(string value) { }

	[CompilerGenerated]
	private void set_name(string value) { }

	[CompilerGenerated]
	protected void set_previousSignal(Signal value) { }

	[CompilerGenerated]
	protected void set_signalProvider(SignalProvider value) { }

	[CompilerGenerated]
	private void set_signalsCounter(int value) { }

	internal SignalStream SetCategory(string streamCategory) { }

	internal SignalStream SetInfoMessage(string message) { }

	internal SignalStream SetName(string streamName) { }

	internal SignalStream SetSignalProvider(SignalProvider provider) { }

}

