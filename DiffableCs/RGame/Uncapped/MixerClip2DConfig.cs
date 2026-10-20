namespace Uncapped;

[DisplayName("2D")]
public class MixerClip2DConfig : BaseClipConfig, IMixerConfig
{
	public MixerTransition2D Mixer2D; //Field offset: 0x20

	public virtual ITransition Transition
	{
		 get { } //Length: 5
	}

	public MixerClip2DConfig() { }

	public virtual ITransition get_Transition() { }

}

