namespace Animancer.FSM;

public interface IKeyedStateMachine
{

	public TKey CurrentKey
	{
		 get { } //Length: 0
	}

	public TKey NextKey
	{
		 get { } //Length: 0
	}

	public TKey PreviousKey
	{
		 get { } //Length: 0
	}

	public object ForceSetState(TKey key) { }

	public TKey get_CurrentKey() { }

	public TKey get_NextKey() { }

	public TKey get_PreviousKey() { }

	public object TryResetState(TKey key) { }

	public object TrySetState(TKey key) { }

}

