namespace Animancer.FSM;

public interface IStateMachine
{

	public object CurrentState
	{
		 get { } //Length: 0
	}

	public object NextState
	{
		 get { } //Length: 0
	}

	public object PreviousState
	{
		 get { } //Length: 0
	}

	public bool CanSetState(object state) { }

	public object CanSetState(IList states) { }

	public void ForceSetState(object state) { }

	public object get_CurrentState() { }

	public object get_NextState() { }

	public object get_PreviousState() { }

	public void SetAllowNullStates(bool allow = true) { }

	public bool TryResetState(object state) { }

	public bool TryResetState(IList states) { }

	public bool TrySetState(object state) { }

	public bool TrySetState(IList states) { }

}

