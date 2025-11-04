namespace Uncapped;

[CreateAssetMenu(fileName = "AttachUnitArmyAbility", menuName = "Scriptable Objects/Abilities/AttachUnitArmyAbility")]
public sealed class AttachUnitArmyAbilityDefinition : AbilityDefinition
{
	[SerializeField]
	private IntKey<UnitType> _unit; //Field offset: 0x48
	[SerializeField]
	private LabelFilter _targetFilter; //Field offset: 0x50

	public LabelFilter TargetFilter
	{
		 get { } //Length: 5
	}

	public IntKey<UnitType> Unit
	{
		 get { } //Length: 4
	}

	public AttachUnitArmyAbilityDefinition() { }

	public LabelFilter get_TargetFilter() { }

	public IntKey<UnitType> get_Unit() { }

	public virtual AbilityConfig ToProto() { }

}

