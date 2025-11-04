namespace Uncapped.UI;

public class UnitStatsVM : ViewModel<UnitModel>, IInjectMenuDependencies
{
	[SerializeField]
	private ShowUIObject<UnitAttackModifierVM> _showRootModifier; //Field offset: 0x58
	[SerializeField]
	private ShowUIObject<UnitAttackModifierVM> _showSubModifier; //Field offset: 0x60
	private UnitStatVM[] _childStatVMs; //Field offset: 0x68
	private List<UnitAttackModifierVM> _attackModifierVMs; //Field offset: 0x70
	private IUIObjectPool _uiPool; //Field offset: 0x78
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x80
	private UnitCounterClientConfig _unitCountersConfig; //Field offset: 0x88
	private DamageModifierDisplayConfig _damageModifierDisplayConfig; //Field offset: 0x90
	private UnitAttackModifierDisplayCache _unitAttackModifierDisplayCache; //Field offset: 0x98
	private IntKey<UnitType> _unitType; //Field offset: 0xA0
	private bool _hasModifiers; //Field offset: 0xA4

	public private bool HasModifiers
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private IntKey<UnitType> UnitType
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public UnitStatsVM() { }

	private void ClearAttackModifierVMs() { }

	public virtual void Create() { }

	private void CreateAttackModifierVMs(IntKey<UnitType> unitType) { }

	public bool get_HasModifiers() { }

	public IntKey<UnitType> get_UnitType() { }

	protected virtual void RefreshViewModel() { }

	private void set_HasModifiers(bool value) { }

	private void set_UnitType(IntKey<UnitType> value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

