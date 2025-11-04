namespace Uncapped;

public class EntityConfigPredicateElement : IntegerElement<EntityConfigPredicateElement, EntityConfigPredicateTable>
{
	public string Name; //Field offset: 0x18
	[SerializeReference]
	public IEntityConfigPredicate Predicate; //Field offset: 0x20

	public EntityConfigPredicateElement() { }

	public virtual string GetName() { }

}

