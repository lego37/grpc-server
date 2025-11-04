namespace Uncapped;

[CreateAssetMenu(fileName = "ContinuesAreaDamageAbility", menuName = "Scriptable Objects/Abilities/Passive/Continues Area Damage")]
public sealed class ContinuesAreaDamageAbility : AbilityDefinition, ITargetConstrainedAbility
{
	public TargetAbilityConstraintDefinition TargetAbilityConstraint; //Field offset: 0x48
	public float DamagePerSecond; //Field offset: 0x50
	public float PulseTimeGap; //Field offset: 0x54
	public bool AllowStacking; //Field offset: 0x58
	[SerializeField]
	private IntKey<PresentationLabel> _areaPresentationLabel; //Field offset: 0x5C
	[SerializeField]
	private IntKey<PresentationLabel> _damagePresentationLabel; //Field offset: 0x60

	private override TargetAbilityConstraintDefinition Uncapped.ITargetConstrainedAbility.TargetAbilityConstraint
	{
		private get { } //Length: 5
	}

	public ContinuesAreaDamageAbility() { }

	public virtual AbilityConfig ToProto() { }

	private override TargetAbilityConstraintDefinition Uncapped.ITargetConstrainedAbility.get_TargetAbilityConstraint() { }

}

