namespace Uncapped.Signals;

[IsReadOnly]
public struct PointerStartHoverPlayerDeckUnitSignal
{
	public readonly EntityConfig UnitEntityConfig; //Field offset: 0x0
	public readonly uint ArmyId; //Field offset: 0x8

	public PointerStartHoverPlayerDeckUnitSignal(EntityConfig entityConfig, uint armyId) { }

}

