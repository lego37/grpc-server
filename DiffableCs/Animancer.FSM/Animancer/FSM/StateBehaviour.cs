namespace Animancer.FSM;

[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.FSM/StateBehaviour")]
public abstract class StateBehaviour : MonoBehaviour, IState
{

	public override bool CanEnterState
	{
		 get { } //Length: 3
	}

	public override bool CanExitState
	{
		 get { } //Length: 3
	}

	protected StateBehaviour() { }

	public override bool get_CanEnterState() { }

	public override bool get_CanExitState() { }

	public override void OnEnterState() { }

	public override void OnExitState() { }

}

