namespace Unity.VisualScripting;

public sealed class AnyState : State
{

	[DoNotSerialize]
	public virtual bool canBeDestination
	{
		 get { } //Length: 3
	}

	public AnyState() { }

	public virtual bool get_canBeDestination() { }

	public virtual void OnBranchTo(Flow flow, IState destination) { }

	public virtual void OnExit(Flow flow, StateExitReason reason) { }

}

