namespace Doozy.Runtime.Reactor.Reactions;

public class FloatReaction : DynamicReaction<Single, Single>
{

	public FloatReaction() { }

	protected virtual void ComputeShake() { }

	protected virtual void ComputeSpring() { }

	public virtual float GetProgressAtValue(float value) { }

	public virtual Reaction SetFrom(float value, bool relative = false) { }

	public virtual Reaction SetTo(float value, bool relative = false) { }

	public virtual Reaction SetValue(float value) { }

	public virtual void UpdateCurrentValue() { }

}

