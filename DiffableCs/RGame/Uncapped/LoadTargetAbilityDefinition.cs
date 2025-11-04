namespace Uncapped;

[CreateAssetMenu(fileName = "LoadTargetAbility", menuName = "Scriptable Objects/Abilities/LoadTarget")]
public sealed class LoadTargetAbilityDefinition : AbilityDefinition, ITargetConstrainedAbility
{
	[SerializeField]
	[Tooltip("Modifier to be activated only during the time the ability owner is containing unit(s)")]
	private IntKey<Modifier>[] _whileContainingModifier; //Field offset: 0x48
	[SerializeField]
	private TargetAbilityConstraintDefinition _targetAbilityConstraint; //Field offset: 0x50
	[SerializeField]
	private int _loadCapacity; //Field offset: 0x58

	public int LoadCapacity
	{
		 get { } //Length: 4
	}

	public override TargetAbilityConstraintDefinition TargetAbilityConstraint
	{
		 get { } //Length: 5
	}

	public IntKey<Modifier>[] WhileContainingModifier
	{
		 get { } //Length: 5
	}

	public LoadTargetAbilityDefinition() { }

	public int get_LoadCapacity() { }

	public override TargetAbilityConstraintDefinition get_TargetAbilityConstraint() { }

	public IntKey<Modifier>[] get_WhileContainingModifier() { }

	public virtual AbilityConfig ToProto() { }

}

