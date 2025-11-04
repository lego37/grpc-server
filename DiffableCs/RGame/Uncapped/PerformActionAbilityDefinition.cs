namespace Uncapped;

[CreateAssetMenu(fileName = "AttackPositionAbility", menuName = "Scriptable Objects/Abilities/Attack Position")]
public sealed class PerformActionAbilityDefinition : AbilityDefinition, ITargetConstrainedAbility
{
	[SerializeField]
	private TargetAbilityConstraintDefinition _targetAbilityConstraint; //Field offset: 0x48
	[Range(0, 3)]
	[Tooltip("Total time to do this attack, controls modifier life time")]
	public float PerformTime; //Field offset: 0x50
	[Range(1, 360)]
	[Tooltip("Controls the size of the arc in which firing is allowed (any unit in the firing cone/arc can be attacked).\nA value of 90º is a standard 'cone' shape. A value of 360º means the unit can attack in all directions without turning")]
	public float PerformArc; //Field offset: 0x54
	public PerformAction[] PerformActions; //Field offset: 0x58
	public IntKey<Modifier>[] AddModifiersOnPerformStart; //Field offset: 0x60
	public IntKey<Modifier>[] RemoveModifiersOnPerformStart; //Field offset: 0x68
	[Tooltip("These modifier only activated if there is casting time")]
	public IntKey<Modifier>[] RemoveModifiersOnPerformEnd; //Field offset: 0x70
	[Tooltip("These modifier only activated if there is casting time")]
	public IntKey<Modifier>[] AddModifiersOnPerformEnd; //Field offset: 0x78

	public override TargetAbilityConstraintDefinition TargetAbilityConstraint
	{
		 get { } //Length: 5
	}

	public PerformActionAbilityDefinition() { }

	public void EnsureValid() { }

	public override TargetAbilityConstraintDefinition get_TargetAbilityConstraint() { }

	private bool ShowSetupModifierField() { }

	public virtual AbilityConfig ToProto() { }

}

