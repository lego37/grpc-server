namespace Uncapped.UI;

public class AbilityDeckSlotVM : ViewModel<AbilityDeckSlotModel>, IInjectMenuDependencies, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
	private bool _hasAbility; //Field offset: 0x58
	private IntKey<ActiveAbilityGroup> _activeAbilityGroup; //Field offset: 0x5C
	[SerializeField]
	private AbilityVM _abilityVM; //Field offset: 0x60
	[SerializeField]
	private InputActionLocalizationVM _inputActionLocalizationVM; //Field offset: 0x68
	private InputActionPanelMappingTable _inputActionPanelMappingTable; //Field offset: 0x70
	private SignalRouter _signalRouter; //Field offset: 0x78
	private bool _isDragging; //Field offset: 0x80
	private bool _isHovering; //Field offset: 0x81

	public private IntKey<ActiveAbilityGroup> ActiveAbilityGroup
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private bool HasAbility
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public AbilityDeckSlotVM() { }

	public IntKey<ActiveAbilityGroup> get_ActiveAbilityGroup() { }

	public bool get_HasAbility() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_ActiveAbilityGroup(IntKey<ActiveAbilityGroup> value) { }

	private void set_HasAbility(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

	private override void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(PointerEventData eventData) { }

}

