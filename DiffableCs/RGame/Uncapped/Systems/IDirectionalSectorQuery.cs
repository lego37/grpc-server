namespace Uncapped.Systems;

public interface IDirectionalSectorQuery
{

	public float2 GetSectorCenter
	{
		 get { } //Length: 0
	}

	public float2[] GetSectorDirections
	{
		 get { } //Length: 0
	}

	public void AddGroupingFilter(IDirectionalSectorRequirement filter) { }

	public float2 get_GetSectorCenter() { }

	public float2[] get_GetSectorDirections() { }

	public void GetReps(uint unitType, ComponentBuffer<Rep> repsEntityId, IntKey<Ability>[] requiredAbilities) { }

	public uint GetRepSituationHash(uint entityId, IReadOnlySimFrameComponentBuffers frame) { }

	public uint GetSectorFilterHash(uint entityId) { }

	public int GetSectorInfoStateCount(IDirectionalSectorRequirement sectorFilter, int sector, out float2 avgPosition) { }

}

