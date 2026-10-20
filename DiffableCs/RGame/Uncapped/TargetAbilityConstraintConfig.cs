namespace Uncapped;

public class TargetAbilityConstraintConfig
{
	public LabelFilter RequiredFilter; //Field offset: 0x10
	public LabelFilter TargetFilter; //Field offset: 0x18
	public float Range; //Field offset: 0x20
	public ArmyFilterType ActivatedArmyFilterType; //Field offset: 0x24

	public TargetAbilityConstraintConfig() { }

	public void FromProto(TargetAbilityConstraint proto) { }

}

