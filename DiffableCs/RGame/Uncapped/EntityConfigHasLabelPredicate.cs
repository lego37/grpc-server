namespace Uncapped;

[DisplayName("Has Label(s) Predicate")]
public class EntityConfigHasLabelPredicate : IEntityConfigPredicate
{
	private enum PassCriteria
	{
		RequireAtLeastOneLabel = 0,
		RequireAllLabels = 1,
	}

	[SerializeField]
	private PassCriteria _passCriteria; //Field offset: 0x10
	[SerializeField]
	private IntKey<EntityLabel>[] _labels; //Field offset: 0x18

	public EntityConfigHasLabelPredicate() { }

	private override bool Uncapped.IEntityConfigPredicate.PassesCondition(EntityConfig entityConfig) { }

}

