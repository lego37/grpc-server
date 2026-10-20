namespace Uncapped;

[DisplayName("Does Bonus Damage to Label Predicate")]
public class EntityConfigDoesBonusDamageToLabelPredicate : IEntityConfigPredicate
{
	[SerializeField]
	private IntKey<EntityLabel> _bonusDamageLabel; //Field offset: 0x10

	public EntityConfigDoesBonusDamageToLabelPredicate() { }

	private override bool Uncapped.IEntityConfigPredicate.PassesCondition(EntityConfig entityConfig) { }

}

