namespace Uncapped;

public class AbilityConfig
{
	protected ResourceCost _resourceCost; //Field offset: 0x10
	protected Prerequisite _prerequisite; //Field offset: 0x18
	protected Charges _charges; //Field offset: 0x20
	[CompilerGenerated]
	private TargetAbilityConstraintConfig <TargetAbilityConstraint>k__BackingField; //Field offset: 0x28
	public bool Delayable; //Field offset: 0x30
	public IntKey<Ability> Key; //Field offset: 0x34
	private UnitLabelCache _unitLabelCache; //Field offset: 0x38

	public private TargetAbilityConstraintConfig TargetAbilityConstraint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public AbilityConfig(UnitLabelCache unitLabelCache) { }

	public bool CanCast(IReadOnlySimFrameComponentBuffers buffers, uint entityId) { }

	public override bool CanCast(IReadOnlySimFrameComponentBuffers buffers, uint entityId, uint armyId) { }

	public static AbilityConfig CreateAbilityByType(AbilityOneofCase abilityCase, Simulation simulation) { }

	public override void FromProto(AbilityConfig abilityConfig, StaticGameData staticGameDataConfigs) { }

	[CompilerGenerated]
	public TargetAbilityConstraintConfig get_TargetAbilityConstraint() { }

	public override Charges GetCharges(uint armyId) { }

	public override Prerequisite GetPrerequisite(uint armyId) { }

	public override ResourceCost GetResourceCost(uint armyId) { }

	public override float GetSupplyCost(uint armyId) { }

	public bool MetCost(ArmyResources currentResources, uint armyId) { }

	public bool MetCost(ArmyResources currentResources, uint armyId, out AbilityCostResult result) { }

	[CompilerGenerated]
	private void set_TargetAbilityConstraint(TargetAbilityConstraintConfig value) { }

}

