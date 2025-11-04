namespace Uncapped;

public class PerformActionAbilityConfig : AbilityConfig, ITargetAbility, IUnitPlacementAbility
{
	private IntKey<UnitType> _performSummonUnit; //Field offset: 0x40
	private StaticGameData _staticGameData; //Field offset: 0x48

	public override bool ExcludesSelf
	{
		 get { } //Length: 3
	}

	private override ResourceCost Uncapped.IUnitPlacementAbility.ResourceCost
	{
		private get { } //Length: 5
	}

	private override float Uncapped.IUnitPlacementAbility.SupplyCost
	{
		private get { } //Length: 4
	}

	private override UnitPlacementRules Uncapped.IUnitPlacementAbility.UnitPlacementRules
	{
		private get { } //Length: 162
	}

	private override IntKey<UnitType> Uncapped.IUnitPlacementAbility.UnitType
	{
		private get { } //Length: 181
	}

	public PerformActionAbilityConfig(UnitLabelCache unitLabelCache) { }

	public virtual void FromProto(AbilityConfig abilityConfig, StaticGameData staticGameDataConfigs) { }

	public override bool get_ExcludesSelf() { }

	private override ResourceCost Uncapped.IUnitPlacementAbility.get_ResourceCost() { }

	private override float Uncapped.IUnitPlacementAbility.get_SupplyCost() { }

	private override UnitPlacementRules Uncapped.IUnitPlacementAbility.get_UnitPlacementRules() { }

	private override IntKey<UnitType> Uncapped.IUnitPlacementAbility.get_UnitType() { }

}

