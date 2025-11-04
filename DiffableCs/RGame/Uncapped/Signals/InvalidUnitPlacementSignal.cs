namespace Uncapped.Signals;

public struct InvalidUnitPlacementSignal
{
	public uint AbilityId; //Field offset: 0x0
	public Vector3 Position; //Field offset: 0x4

	public InvalidUnitPlacementSignal(uint abilityId, Vector3 position) { }

}

