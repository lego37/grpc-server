namespace Uncapped;

[RequireComponent(typeof(Button))]
public class ControlGroupButtonAction : BindButtonToInputAction, IPointerExitHandler, IEventSystemHandler, IInjectGameDependencies, ICreateHandler, IReleaseHandler
{
	[SerializeField]
	private LocalizedString _selectAllArmyString; //Field offset: 0x68
	[SerializeField]
	private int _controlGroupIndex; //Field offset: 0x70
	[FormerlySerializedAs("UnitCountText")]
	[SerializeField]
	private TMP_Text _unitCountText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text _controlGroupHotkeyText; //Field offset: 0x80
	[SerializeField]
	private UIContainer _pressedHighlightContainer; //Field offset: 0x88
	[SerializeField]
	private GameObject _iconBehaviorGameObject; //Field offset: 0x90
	[SerializeField]
	private ColorAnimator _selectionIconColorAnimator; //Field offset: 0x98
	[SerializeField]
	private ColorAnimator _iconAvailablityColorAnimator; //Field offset: 0xA0
	private UnitSelector _unitSelector; //Field offset: 0xA8
	private SignalRouter _signalRouter; //Field offset: 0xB0
	private ControlGroup _controlGroup; //Field offset: 0xB8
	private bool _isPointerOver; //Field offset: 0xC0

	public ControlGroupButtonAction() { }

	private void ControlGroup_ContentsChanged(ControlGroupChangedSignal signal) { }

	public virtual void OnPointerEnter(PointerEventData eventData) { }

	private void OnSelectionChanged(object sender, SelectionChangedArgs e) { }

	private void OnStringLoadComplete(AsyncOperationHandle<String> obj) { }

	protected virtual void PerformButtonAction(ButtonActivationInfo buttonActivatedInfo) { }

	protected virtual void PerformButtonDown(ButtonActivationInfo buttonActivatedInfo) { }

	protected virtual void RefreshButtonVisual() { }

	public void SetControlGroup(ControlGroup controlGroup) { }

	protected virtual bool ShouldHighlight() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private override void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(PointerEventData eventData) { }

	private void UpdateUnitCountText(int unitCount) { }

}

