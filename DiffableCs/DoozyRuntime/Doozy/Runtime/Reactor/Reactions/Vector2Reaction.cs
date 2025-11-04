namespace Doozy.Runtime.Reactor.Reactions;

public class Vector2Reaction : DynamicReaction<Vector2, Vector2>
{

	public Vector2Reaction() { }

	protected virtual void ComputeShake() { }

	protected virtual void ComputeSpring() { }

	public virtual float GetProgressAtValue(Vector2 value) { }

	public virtual Reaction SetFrom(Vector2 value, bool relative = false) { }

	public virtual Reaction SetTo(Vector2 value, bool relative = false) { }

	public virtual Reaction SetValue(Vector2 value) { }

	public virtual void UpdateCurrentValue() { }

}

