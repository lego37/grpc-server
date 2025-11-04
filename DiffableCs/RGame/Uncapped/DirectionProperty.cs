namespace Uncapped;

[DisplayName("Direction")]
[Mixer2DProperty]
public class DirectionProperty : IAnimationProperty, IEventProperty
{
	public float FadeDuration; //Field offset: 0x10

	public DirectionProperty() { }

	public virtual string ToString() { }

	private override void Uncapped.IAnimationProperty.Apply(IEventOwner eventOwner, AnimationEventRunTime runtime) { }

}

