namespace Uncapped;

[CreateAssetMenu(fileName = "EnterTargetAbility", menuName = "Scriptable Objects/Abilities/EnterTarget")]
public sealed class EnterTargetAbilityDefinition : AbilityDefinition, ITargetConstrainedAbility
{
	[SerializeField]
	private TargetAbilityConstraintDefinition _targetAbilityConstraint; //Field offset: 0x48
	[SerializeField]
	private int _loadSize; //Field offset: 0x50

	public int LoadSize
	{
		 get { } //Length: 4
	}

	public override TargetAbilityConstraintDefinition TargetAbilityConstraint
	{
		 get { } //Length: 5
	}

	public EnterTargetAbilityDefinition() { }

	public int get_LoadSize() { }

	public override TargetAbilityConstraintDefinition get_TargetAbilityConstraint() { }

	public virtual AbilityConfig ToProto() { }

}

