namespace Animancer.FSM;

public interface IState
{

	public bool CanEnterState
	{
		 get { } //Length: 0
	}

	public bool CanExitState
	{
		 get { } //Length: 0
	}

	public bool get_CanEnterState() { }

	public bool get_CanExitState() { }

	public void OnEnterState() { }

	public void OnExitState() { }

}

