namespace Uncapped;

public class HasStartedResearchCastable : ICastableCondition
{
	[SerializeField]
	private TechBuilding _building; //Field offset: 0x10
	[SerializeField]
	private TechTier _tier; //Field offset: 0x14

	public HasStartedResearchCastable() { }

	public override bool CanCast(Simulation simulation, SimPlayer simPlayer) { }

	internal static bool HasStartedResearch(Simulation simulation, SimPlayer simPlayer, TechBuilding building, TechTier tier) { }

}

