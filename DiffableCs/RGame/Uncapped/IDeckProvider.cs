namespace Uncapped;

public interface IDeckProvider
{

	public AbilityButton GetTechBuildingAbilityButton(TechBuilding building) { }

	public bool TryGetAbilityCasters(AbilityGroup abilityGroup, out List<ICreateUnitDeckAbility>& abilityCasters) { }

	public bool TryGetTechAbility(TechBuilding techBuilding, TechTier techTier, out AbilityGroup abilityGroup) { }

	public bool TryGetUnitUnlocks(TechBuilding techBuilding, TechTier techTier, out List<ICreateUnitDeckAbility>& unitUnlocks) { }

}

