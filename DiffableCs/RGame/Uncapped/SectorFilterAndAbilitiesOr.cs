namespace Uncapped;

public class SectorFilterAndAbilitiesOr : IDirectionalSectorRequirement
{
	public IntKey<DirectionalSectorPriorityFilterType> SectorFilterType; //Field offset: 0x10
	public IntKey<Ability>[] AbilityOrList; //Field offset: 0x18
	private UInt32[] _situationHashCache; //Field offset: 0x20

	private override UInt32[] Uncapped.Systems.IDirectionalSectorRequirement.PossibleSituationHashs
	{
		private get { } //Length: 470
	}

	public SectorFilterAndAbilitiesOr() { }

	private override UInt32[] Uncapped.Systems.IDirectionalSectorRequirement.get_PossibleSituationHashs() { }

	private override bool Uncapped.Systems.IDirectionalSectorRequirement.GetSituationHashForEntityInstance(Simulation sim, PresentationComponentBuffers presentationBuffers, Unit unit, uint entityId, out uint hash) { }

}

