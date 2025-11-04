namespace Uncapped;

[DisplayName("Can Target Label(s) Predicate")]
public class EntityConfigCanTargetLabelPredicate : IEntityConfigPredicate
{
	[SerializeField]
	private IntKey<EntityLabel>[] _mustTargetLabels; //Field offset: 0x10
	[SerializeField]
	private IntKey<EntityLabel>[] _cannotTargetLabels; //Field offset: 0x18

	public EntityConfigCanTargetLabelPredicate() { }

	private override bool Uncapped.IEntityConfigPredicate.PassesCondition(EntityConfig entityConfig) { }

}

