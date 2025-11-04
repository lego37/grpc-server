namespace Doozy.Runtime.UIManager.Nodes.Listeners;

public class BackButtonNodyListener : BaseNodyListener
{
	[CompilerGenerated]
	private readonly UnityAction<Signal> <callback>k__BackingField; //Field offset: 0x28

	private UnityAction<Signal> callback
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public BackButtonNodyListener(FlowNode node, UnityAction<Signal> callback) { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	[CompilerGenerated]
	private UnityAction<Signal> get_callback() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

