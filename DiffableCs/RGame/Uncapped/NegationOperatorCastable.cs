namespace Uncapped;

public class NegationOperatorCastable : ICastableCondition
{
	[SerializeReference]
	private ICastableCondition _castableCondition; //Field offset: 0x10

	public NegationOperatorCastable() { }

	private override bool Uncapped.ICastableCondition.CanCast(Simulation simulation, SimPlayer simPlayer) { }

}

