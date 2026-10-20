namespace Doozy.Runtime.Reactor.Reactions;

public class ColorReaction : DynamicReaction<Color, Color>
{

	public ColorReaction() { }

	protected virtual void ComputeShake() { }

	protected virtual void ComputeSpring() { }

	public virtual float GetProgressAtValue(Color value) { }

	public virtual Reaction SetFrom(Color value, bool relative = false) { }

	public virtual Reaction SetTo(Color value, bool relative = false) { }

	public virtual Reaction SetValue(Color value) { }

	public virtual void UpdateCurrentValue() { }

}

