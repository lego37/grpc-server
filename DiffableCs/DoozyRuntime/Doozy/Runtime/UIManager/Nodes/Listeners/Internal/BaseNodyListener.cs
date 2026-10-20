namespace Doozy.Runtime.UIManager.Nodes.Listeners.Internal;

public abstract class BaseNodyListener
{
	[CompilerGenerated]
	private readonly SignalReceiver <receiver>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly FlowNode <node>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <isConnected>k__BackingField; //Field offset: 0x20

	protected private bool isConnected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	protected static bool multiplayerMode
	{
		 get { } //Length: 68
	}

	protected FlowNode node
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected SignalReceiver receiver
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected BaseNodyListener(FlowNode node) { }

	protected abstract void ConnectReceiver() { }

	protected abstract void DisconnectReceiver() { }

	[CompilerGenerated]
	protected bool get_isConnected() { }

	protected static bool get_multiplayerMode() { }

	[CompilerGenerated]
	protected FlowNode get_node() { }

	[CompilerGenerated]
	protected SignalReceiver get_receiver() { }

	protected abstract void ProcessSignal(Signal signal) { }

	[CompilerGenerated]
	private void set_isConnected(bool value) { }

	public override void Start() { }

	public override void Stop() { }

}

