namespace Doozy.Runtime.UIManager.Nodes.Listeners;

public class UIViewNodyListener : BaseNodyListener
{
	[CompilerGenerated]
	private readonly UnityAction<UIViewSignalData> <callback>k__BackingField; //Field offset: 0x28

	private UnityAction<UIViewSignalData> callback
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public UIViewNodyListener(FlowNode node, UnityAction<UIViewSignalData> callback) { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	[CompilerGenerated]
	private UnityAction<UIViewSignalData> get_callback() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

