namespace Doozy.Runtime.Reactor.Reactions;

public class Vector3Reaction : DynamicReaction<Vector3, Vector3>
{

	public Vector3Reaction() { }

	protected virtual void ComputeShake() { }

	protected virtual void ComputeSpring() { }

	public virtual float GetProgressAtValue(Vector3 value) { }

	public virtual Reaction SetFrom(Vector3 value, bool relative = false) { }

	public virtual Reaction SetTo(Vector3 value, bool relative = false) { }

	public virtual Reaction SetValue(Vector3 value) { }

	public virtual void UpdateCurrentValue() { }

}

