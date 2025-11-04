namespace Doozy.Runtime.UIManager.Nodes.Listeners;

public class UIToggleNodyListener : BaseNodyListener
{
	[CompilerGenerated]
	private readonly UnityAction<UIToggleSignalData> <callback>k__BackingField; //Field offset: 0x28

	private UnityAction<UIToggleSignalData> callback
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public UIToggleNodyListener(FlowNode node, UnityAction<UIToggleSignalData> callback) { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	[CompilerGenerated]
	private UnityAction<UIToggleSignalData> get_callback() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

