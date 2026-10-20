namespace Doozy.Runtime.UIManager.Nodes.Listeners;

public class UIButtonNodyListener : BaseNodyListener
{
	[CompilerGenerated]
	private readonly UnityAction<UIButtonSignalData> <callback>k__BackingField; //Field offset: 0x28

	private UnityAction<UIButtonSignalData> callback
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public UIButtonNodyListener(FlowNode node, UnityAction<UIButtonSignalData> callback) { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	[CompilerGenerated]
	private UnityAction<UIButtonSignalData> get_callback() { }

	protected virtual void ProcessSignal(Signal signal) { }

}

