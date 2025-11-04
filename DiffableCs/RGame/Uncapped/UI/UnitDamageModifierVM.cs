namespace Uncapped.UI;

public class UnitDamageModifierVM : ViewModel<UnitDamageModifierModel>, IInjectMenuDependencies
{
	private DamageModifierDisplayConfig _damageModifierDisplayConfig; //Field offset: 0x58
	private float _baseDamageValue; //Field offset: 0x60
	private float _modifiedDamageValue; //Field offset: 0x64
	private DamageModifierSign _modifierSign; //Field offset: 0x68

	public private float BaseDamage
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public private float ModifiedDamage
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public private DamageModifierSign ModifierSign
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public UnitDamageModifierVM() { }

	public float get_BaseDamage() { }

	public float get_ModifiedDamage() { }

	public DamageModifierSign get_ModifierSign() { }

	protected virtual void RefreshViewModel() { }

	private void set_BaseDamage(float value) { }

	private void set_ModifiedDamage(float value) { }

	private void set_ModifierSign(DamageModifierSign value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

}

