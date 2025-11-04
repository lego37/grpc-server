namespace Uncapped;

public class EntityConfigAttributeFieldValue : IEntityConfigFieldValueCalculator
{
	[SerializeField]
	private AttributeType _attributeType; //Field offset: 0x10

	public EntityConfigAttributeFieldValue() { }

	private override float Uncapped.IEntityConfigFieldValueCalculator.GetValue(EntityConfig entityConfig) { }

}

