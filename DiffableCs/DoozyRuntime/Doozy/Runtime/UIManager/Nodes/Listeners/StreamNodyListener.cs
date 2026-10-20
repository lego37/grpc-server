namespace Doozy.Runtime.UIManager.Nodes.Listeners;

public class StreamNodyListener : BaseNodyListener
{
	[CompilerGenerated]
	private readonly SignalPayload <payload>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly UnityAction <callback>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private SignalStream <stream>k__BackingField; //Field offset: 0x38

	private UnityAction callback
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private SignalPayload payload
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private SignalStream stream
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public StreamNodyListener(FlowNode node, SignalPayload payload, UnityAction callback) { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	[CompilerGenerated]
	private UnityAction get_callback() { }

	[CompilerGenerated]
	private SignalPayload get_payload() { }

	[CompilerGenerated]
	private SignalStream get_stream() { }

	protected virtual void ProcessSignal(Signal signal) { }

	[CompilerGenerated]
	private void set_stream(SignalStream value) { }

}

