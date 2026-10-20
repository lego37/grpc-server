namespace Uncapped;

public class UIPlayerDeckUnit : MonoBehaviour, IInjectGameDependencies, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private Image _unitImage; //Field offset: 0x20
	[SerializeField]
	private Image _lockedImage; //Field offset: 0x28
	[SerializeField]
	private GameObject _bgImage; //Field offset: 0x30
	[SerializeField]
	private GameObject _bgImageLocked; //Field offset: 0x38
	[SerializeField]
	private UIUnitDetailsToggleField[] _toggles; //Field offset: 0x40
	[SerializeField]
	private Color _lockedColor; //Field offset: 0x48
	[SerializeField]
	private Color _unlockedColor; //Field offset: 0x58
	[SerializeField]
	private IntKey<ColorType> _cooldownActiveColor; //Field offset: 0x68
	[SerializeField]
	private IntKey<ColorType> _cooldownInactiveColor; //Field offset: 0x6C
	[SerializeField]
	private UnitTraitsVM _unitTraitsVM; //Field offset: 0x70
	[SerializeField]
	private GameObject _unitTooltip; //Field offset: 0x78
	[SerializeField]
	private GameObject _hoverHighlight; //Field offset: 0x80
	[SerializeField]
	private GameObject _countersHighlight; //Field offset: 0x88
	[SerializeField]
	private GameObject _counteredByHighlight; //Field offset: 0x90
	[SerializeField]
	private GameObject _countersHighlightLocked; //Field offset: 0x98
	[SerializeField]
	private GameObject _counteredByHighlightLocked; //Field offset: 0xA0
	private SignalRouter _signalRouter; //Field offset: 0xA8
	private UnitCounterClientConfig _unitCountersConfig; //Field offset: 0xB0
	private EntityConfig _entityConfig; //Field offset: 0xB8
	private uint _armyId; //Field offset: 0xC0
	private bool _isUnlocked; //Field offset: 0xC4

	public UIPlayerDeckUnit() { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	private void ResetCountersHighlights() { }

	public void ResetState() { }

	private void SetCounteredByHighlight(bool active) { }

	private void SetCountersHighlight(bool active) { }

	private void SetUnitHoverHighlight(bool active) { }

	private void SetUnitTooltip(bool active) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	public void UpdateCounterHighLight(EntityConfig sourceUnit) { }

	public void UpdateTechInfo(Unit hq) { }

	public void UpdateUnit(EntityConfig entityConfig, uint armyId) { }

	private void UpdateUnlockedProgress(float progress) { }

}

