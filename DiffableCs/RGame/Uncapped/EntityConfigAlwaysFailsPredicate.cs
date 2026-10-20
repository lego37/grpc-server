namespace Uncapped;

[DisplayName("Always Fail Predicate")]
public class EntityConfigAlwaysFailsPredicate : IEntityConfigPredicate
{

	public EntityConfigAlwaysFailsPredicate() { }

	private override bool Uncapped.IEntityConfigPredicate.PassesCondition(EntityConfig entityConfig) { }

}

