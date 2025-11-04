namespace Uncapped;

[DisplayName("Animation Mask Fade")]
public class AnimationMaskFadeProperties : IEventProperty
{
	public float FadeOutTime; //Field offset: 0x10
	public float FadeInTime; //Field offset: 0x14

	public AnimationMaskFadeProperties() { }

	public virtual string ToString() { }

}

