namespace Uncapped;

public class SimStats
{
	private const int GrowAmount = 48; //Field offset: 0x0
	internal FixedCapacityArray<UnitTrack> _killsBuffer; //Field offset: 0x10
	internal FixedCapacityArray<UnitTrack> _lossesBuffer; //Field offset: 0x18
	internal FixedCapacityArray<UnitTrack> _builtBuffer; //Field offset: 0x20
	internal FixedCapacityArray<AbilityUseTrack> _abilityUsetBuffer; //Field offset: 0x28
	internal FixedCapacityArray<ResourceTrack> _resourcesBuffer; //Field offset: 0x30
	internal FixedCapacityArray<ResourceTrack> _resourcesSpentBuffer; //Field offset: 0x38
	internal FixedCapacityArray<TechTrack> _techBuffer; //Field offset: 0x40
	internal FixedCapacityArray<Int32> _actionsTracker; //Field offset: 0x48
	internal FixedCapacityArray<Int32> _effectiveActionsTracker; //Field offset: 0x50
	internal FixedCapacityArray<ExpansionTimeStamp> _expansionTimestamps; //Field offset: 0x58
	internal FixedCapacityArray<ExpansionTimeStamp> _destroyedExpansionTimestamps; //Field offset: 0x60
	internal FixedCapacityArray<TechTimeStamp> _techTimestamps; //Field offset: 0x68
	internal FixedCapacityArray<Int32> _maxSupplyTracker; //Field offset: 0x70
	internal FixedCapacityArray<Int32> _supplyTracker; //Field offset: 0x78

	public ReadOnlySpan<AbilityUseTrack> AbilityUseBuffer
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<Int32> ActionsTracker
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<UnitTrack> BuiltBuffer
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<ExpansionTimeStamp> DestroyedExpansionTimestamps
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<Int32> EffectiveActionsTracker
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<ExpansionTimeStamp> ExpansionTimestamps
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<UnitTrack> KillsBuffer
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<UnitTrack> LossesBuffer
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<Int32> MaxSupplyTracker
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<ResourceTrack> ResourcesBuffer
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<ResourceTrack> ResourcesSpentBuffer
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<Int32> SupplyTracker
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<TechTrack> TechBuffer
	{
		 get { } //Length: 247
	}

	public ReadOnlySpan<TechTimeStamp> TechTimestamps
	{
		 get { } //Length: 247
	}

	public SimStats() { }

	internal static void EnsureCapacity(ref FixedCapacityArray<TContent>& targetBuffer, int requriedCapacity) { }

	public ReadOnlySpan<AbilityUseTrack> get_AbilityUseBuffer() { }

	public ReadOnlySpan<Int32> get_ActionsTracker() { }

	public ReadOnlySpan<UnitTrack> get_BuiltBuffer() { }

	public ReadOnlySpan<ExpansionTimeStamp> get_DestroyedExpansionTimestamps() { }

	public ReadOnlySpan<Int32> get_EffectiveActionsTracker() { }

	public ReadOnlySpan<ExpansionTimeStamp> get_ExpansionTimestamps() { }

	public ReadOnlySpan<UnitTrack> get_KillsBuffer() { }

	public ReadOnlySpan<UnitTrack> get_LossesBuffer() { }

	public ReadOnlySpan<Int32> get_MaxSupplyTracker() { }

	public ReadOnlySpan<ResourceTrack> get_ResourcesBuffer() { }

	public ReadOnlySpan<ResourceTrack> get_ResourcesSpentBuffer() { }

	public ReadOnlySpan<Int32> get_SupplyTracker() { }

	public ReadOnlySpan<TechTrack> get_TechBuffer() { }

	public ReadOnlySpan<TechTimeStamp> get_TechTimestamps() { }

}

