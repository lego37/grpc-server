namespace Uncapped;

public abstract class AbstractBindButtonToInputAction : MonoEventProvider, IPointerEnterHandler, IEventSystemHandler, IDragHandler, IPointerDownHandler, IPointerUpHandler, IInitializeHandler, IReleaseHandler
{
	protected const int DefaultTweenRunnerID = 0; //Field offset: 0x0
	private static PointerEventData InputActionEventData; //Field offset: 0x0
	[SerializeField]
	private InputActionReference _inputAction; //Field offset: 0x30
	[SerializeField]
	protected bool _allowInputWhenDisabled; //Field offset: 0x38
	[SerializeReference]
	private UITween _buttonPressedTween; //Field offset: 0x40
	private int _buttonPressedTweenHandle; //Field offset: 0x48

	protected abstract Selectable Button
	{
		 get { } //Length: 0
	}

	public InputActionReference InputAction
	{
		 get { } //Length: 5
	}

	protected AbstractBindButtonToInputAction() { }

	protected void ActionHotkeyDepressed(CallbackContext context) { }

	private void ActionHotkeyPerformed(CallbackContext context) { }

	protected void ActionHotkeyReleased(CallbackContext context) { }

	protected override void Awake() { }

	protected override bool CanPressTween() { }

	protected abstract Selectable get_Button() { }

	public InputActionReference get_InputAction() { }

	public string GetHotKeyName() { }

	protected virtual void OnDisable() { }

	public override void OnDrag(PointerEventData eventData) { }

	protected override void OnEnable() { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	protected override void PerformButtonAction(ButtonActivationInfo buttonActivationInfo) { }

	protected override void PerformButtonDown(ButtonActivationInfo buttonActivatedInfo) { }

	protected override void PerformButtonUp(ButtonActivationInfo buttonActivatedInfo) { }

	protected abstract void RegisterButtonActionListener() { }

	protected void RegisterInputActionListeners() { }

	public override void Release() { }

	protected void SimulateMouseDown() { }

	protected void SimulateMouseUp() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(PointerEventData eventData) { }

	protected abstract void UnregisterButtonActionListener() { }

	protected void UnregisterInputActionListeners() { }

}

