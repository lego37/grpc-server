namespace Uncapped.Collections;

public interface IReadOnlyUnitSelectionSet : IReadOnlySet<UInt32>, IReadOnlyCollection<UInt32>, IEnumerable<UInt32>, IEnumerable
{

	public Enumerator GetEnumerator() { }

	public uint GetSelectionLeader() { }

	public SelectedEntitiesOfType GetUnitsOfType(IntKey<UnitType> unitType) { }

	public SelectedEntitiesWithAbility GetUnitsWithAbility(AbilityGroup abilityGroup) { }

	public SelectedUnitTypes GetUnitTypes() { }

	public SelectedUnitTypeAndAbilities GetUnitTypesWithAbility(AbilityGroup abilityGroup) { }

}

