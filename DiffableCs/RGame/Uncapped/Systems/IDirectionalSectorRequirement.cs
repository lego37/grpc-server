namespace Uncapped.Systems;

public interface IDirectionalSectorRequirement
{

	public UInt32[] PossibleSituationHashs
	{
		 get { } //Length: 0
	}

	public UInt32[] get_PossibleSituationHashs() { }

	public bool GetSituationHashForEntityInstance(Simulation sim, PresentationComponentBuffers presentationBuffers, Unit unit, uint entityId, out uint hash) { }

}

