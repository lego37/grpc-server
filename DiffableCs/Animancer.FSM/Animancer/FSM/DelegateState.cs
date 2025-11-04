namespace Animancer.FSM;

public class DelegateState : IState
{
	public Func<Boolean> canEnter; //Field offset: 0x10
	public Func<Boolean> canExit; //Field offset: 0x18
	public Action onEnter; //Field offset: 0x20
	public Action onExit; //Field offset: 0x28

	public override bool CanEnterState
	{
		 get { } //Length: 27
	}

	public override bool CanExitState
	{
		 get { } //Length: 27
	}

	public DelegateState() { }

	public override bool get_CanEnterState() { }

	public override bool get_CanExitState() { }

	public override void OnEnterState() { }

	public override void OnExitState() { }

}

