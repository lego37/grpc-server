namespace Uncapped;

[DisplayName("Movement")]
[Mixer2DProperty]
[MixerProperty]
public class MovementProperty : IAnimationProperty, IEventProperty
{
	public float FadeDuration; //Field offset: 0x10

	public MovementProperty() { }

	public virtual string ToString() { }

	private override void Uncapped.IAnimationProperty.Apply(IEventOwner eventOwner, AnimationEventRunTime runtime) { }

}

