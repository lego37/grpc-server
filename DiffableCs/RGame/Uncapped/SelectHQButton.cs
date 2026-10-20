namespace Uncapped;

[RequireComponent(typeof(Button))]
public class SelectHQButton : BindButtonToInputAction, IPointerExitHandler, IEventSystemHandler, IInjectGameDependencies, ICreateHandler, IReleaseHandler
{
	[SerializeField]
	private LocalizedString _selectHQButton; //Field offset: 0x68
	[SerializeField]
	private UIContainer _pressedHighlightContainer; //Field offset: 0x70
	[SerializeField]
	private GameObject _iconBehaviorGameObject; //Field offset: 0x78
	[SerializeField]
	private ColorAnimator _selectionIconColorAnimator; //Field offset: 0x80
	private UnitSelector _unitSelector; //Field offset: 0x88
	private UnitManager _unitManager; //Field offset: 0x90
	private Simulation _simulation; //Field offset: 0x98
	private SignalRouter _signalRouter; //Field offset: 0xA0
	private bool _isPointerOver; //Field offset: 0xA8

	public SelectHQButton() { }

	public virtual void OnPointerEnter(PointerEventData eventData) { }

	private void OnSelectionChanged(object sender, SelectionChangedArgs e) { }

	private void OnStringLoadComplete(AsyncOperationHandle<String> obj) { }

	protected virtual void PerformButtonAction(ButtonActivationInfo buttonActivatedInfo) { }

	protected virtual void PerformButtonDown(ButtonActivationInfo buttonActivatedInfo) { }

	protected virtual void RefreshButtonVisual() { }

	protected virtual bool ShouldHighlight() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private override void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(PointerEventData eventData) { }

}

