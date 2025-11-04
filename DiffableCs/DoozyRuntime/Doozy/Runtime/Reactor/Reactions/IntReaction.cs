namespace Doozy.Runtime.Reactor.Reactions;

public class IntReaction : DynamicReaction<Int32, Int32>
{

	public IntReaction() { }

	protected virtual void ComputeShake() { }

	protected virtual void ComputeSpring() { }

	public virtual float GetProgressAtValue(int value) { }

	public virtual Reaction SetFrom(int value, bool relative = false) { }

	public virtual Reaction SetTo(int value, bool relative = false) { }

	public virtual Reaction SetValue(int value) { }

	public virtual void UpdateCurrentValue() { }

}

