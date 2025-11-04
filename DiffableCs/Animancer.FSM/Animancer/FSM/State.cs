namespace Animancer.FSM;

public abstract class State : IState
{

	public override bool CanEnterState
	{
		 get { } //Length: 3
	}

	public override bool CanExitState
	{
		 get { } //Length: 3
	}

	protected State() { }

	public override bool get_CanEnterState() { }

	public override bool get_CanExitState() { }

	public override void OnEnterState() { }

	public override void OnExitState() { }

}

