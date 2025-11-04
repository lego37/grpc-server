namespace Uncapped;

public class TargetAbilityConstraintDefinition
{
	public LabelFilter RequiredFilter; //Field offset: 0x10
	[HideInScriptableObject(typeof(UnitDefinition))]
	public LabelFilter TargetFilter; //Field offset: 0x18
	[Range(0, 1000)]
	[Tooltip("Maximum range of attack in meters")]
	public float Range; //Field offset: 0x20
	[Tooltip("For example, what army filter to use when activate ability and left click")]
	public ArmyFilterType ActivatedArmyFilterType; //Field offset: 0x24

	public TargetAbilityConstraintDefinition() { }

	public TargetAbilityConstraint ToProto() { }

}

