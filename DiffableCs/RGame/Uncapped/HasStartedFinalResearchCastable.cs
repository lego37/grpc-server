namespace Uncapped;

public class HasStartedFinalResearchCastable : ICastableCondition
{
	[SerializeField]
	private TechBuilding _building; //Field offset: 0x10

	public HasStartedFinalResearchCastable() { }

	private override bool Uncapped.ICastableCondition.CanCast(Simulation simulation, SimPlayer simPlayer) { }

}

