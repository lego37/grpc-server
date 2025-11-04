namespace Animancer.FSM;

public interface IOwnedState : IState
{

	public StateMachine<TState> OwnerStateMachine
	{
		 get { } //Length: 0
	}

	public StateMachine<TState> get_OwnerStateMachine() { }

}

