namespace Uncapped;

[CreateAssetMenu(fileName = "UnitCounterConfigDefinition", menuName = "Scriptable Objects/Unit Counter Client Configuration")]
public class UnitCounterClientConfig : ScriptableObject
{
	public static UnitTrait[] DisplayUnitTraits; //Field offset: 0x0
	[HideInInspector]
	public UnitTrait[] Counters; //Field offset: 0x18
	[HideInInspector]
	public IntKey<EntityConfigPredicateElement>[] TraitPredicates; //Field offset: 0x20
	public IntKey<EntityConfigPredicateElement> CanAttackAirDomainPredicate; //Field offset: 0x28
	public IntKey<EntityConfigPredicateElement> CanAttackGroundDomainPredicate; //Field offset: 0x2C

	private static UnitCounterClientConfig() { }

	public UnitCounterClientConfig() { }

	public UnitTrait GetCounteredBy(UnitTrait traits) { }

	public UnitTrait GetCounters(UnitTrait traits) { }

	public static int GetTraitDisplayIndex(UnitTrait trait) { }

	public UnitTrait ResolveTargetDomains(EntityConfig entityConfig) { }

	public UnitTrait ResolveTraits(EntityConfig entityConfig, TraitsFilter traitsFilter) { }

	public CounterResult ResolveUnitCounterRelationship(EntityConfig sourceUnit, EntityConfig targetUnit) { }

}

