namespace Uncapped;

public class AlwaysCastable : ICastableCondition
{

	public AlwaysCastable() { }

	private override bool Uncapped.ICastableCondition.CanCast(Simulation simulation, SimPlayer simPlayer) { }

}

