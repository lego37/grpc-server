namespace Uncapped;

public class UnitDetailsFieldConfig : IntegerElement<UnitDetailsFieldConfig, UnitDetailsFieldConfigTable>
{
	public string Name; //Field offset: 0x18
	public RangeValueConfig RangeValueConfig; //Field offset: 0x20
	[SerializeReference]
	public IEntityConfigFieldValueCalculator ValueCalculator; //Field offset: 0x28
	[SerializeReference]
	public IEntityConfigValueModifier[] ValueModifiers; //Field offset: 0x30
	[SerializeReference]
	public IEntityConfigRangeModifier[] RangeModifiers; //Field offset: 0x38

	public UnitDetailsFieldConfig() { }

	public int CalculateRange(EntityConfig entityConfig) { }

	public float CalculateValue(EntityConfig entityConfig) { }

	public virtual string GetName() { }

}

