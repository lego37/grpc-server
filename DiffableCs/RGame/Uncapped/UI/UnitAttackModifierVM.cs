namespace Uncapped.UI;

public class UnitAttackModifierVM : ViewModel<UnitAttackModifierModel>
{
	[SerializeField]
	private UnitDamageModifierVM _damageModifierVM; //Field offset: 0x58
	[SerializeField]
	private UnitDamageModifierVM _damageModifier2v2VM; //Field offset: 0x60
	private string _targetRequirement; //Field offset: 0x68
	private string _tooltipText; //Field offset: 0x70
	private UnitTrait _unitTraits; //Field offset: 0x78
	private bool _has2v2Damage; //Field offset: 0x7C

	public private bool Has2v2Damage
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private string TargetRequirement
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private string TooltipText
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private UnitTrait UnitTraits
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public UnitAttackModifierVM() { }

	public bool get_Has2v2Damage() { }

	public string get_TargetRequirement() { }

	public string get_TooltipText() { }

	public UnitTrait get_UnitTraits() { }

	protected virtual void RefreshViewModel() { }

	private void set_Has2v2Damage(bool value) { }

	private void set_TargetRequirement(string value) { }

	private void set_TooltipText(string value) { }

	private void set_UnitTraits(UnitTrait value) { }

}

