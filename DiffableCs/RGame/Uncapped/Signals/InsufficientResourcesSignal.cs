namespace Uncapped.Signals;

public struct InsufficientResourcesSignal
{
	public uint AbilityId; //Field offset: 0x0
	public bool InsufficientHealth; //Field offset: 0x4
	public bool InsufficientPrimaryResource; //Field offset: 0x5
	public bool InsufficientSecondaryResource; //Field offset: 0x6
	public bool InsufficientSupply; //Field offset: 0x7

	public InsufficientResourcesSignal(uint abilityId, bool insufficientHealth, bool insufficientPrimaryResource, bool insufficientSecondaryResource, bool insufficientSupply) { }

}

