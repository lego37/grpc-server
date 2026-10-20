namespace Uncapped;

public interface IMainStateProvider
{

	public FSMState<RGameSingleton> CurrentState
	{
		 get { } //Length: 0
	}

	public FSMState<RGameSingleton> get_CurrentState() { }

}

