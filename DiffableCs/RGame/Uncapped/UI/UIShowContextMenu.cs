namespace Uncapped.UI;

public class UIShowContextMenu : MonoBehaviour, ICreateHandler, IInjectMenuDependencies, IInitializeHandler, IReleaseHandler, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private UIView _view; //Field offset: 0x20
	[SerializeField]
	private bool _showOnRightClick; //Field offset: 0x28
	[SerializeField]
	private bool _showOnLeftClick; //Field offset: 0x29
	private SignalReceiver _signalReceiver; //Field offset: 0x30
	private SignalStream _clickReleaseStream; //Field offset: 0x38
	private SignalStream _rightClickReleaseStream; //Field offset: 0x40
	private SignalRouter _signalRouter; //Field offset: 0x48
	private bool _enableContextMenu; //Field offset: 0x50

	public bool EnableContextMenu
	{
		 get { } //Length: 5
		 set { } //Length: 51
	}

	public UIShowContextMenu() { }

	public bool get_EnableContextMenu() { }

	private void OnClickReleaseSignal(Signal signal) { }

	private void OnDragAndDropStarted(DragAndDropStartedSignal signal) { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public void set_EnableContextMenu(bool value) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

