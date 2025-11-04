namespace Uncapped;

public class EntityConfigOverrideUnitRange : IEntityConfigRangeModifier
{
	[SerializeField]
	private IntKey<UnitType> _unitType; //Field offset: 0x10
	[SerializeField]
	private int _overrideRange; //Field offset: 0x14

	public EntityConfigOverrideUnitRange() { }

	private override int Uncapped.IEntityConfigRangeModifier.ModifyRange(EntityConfig entityConfig, int range) { }

}

