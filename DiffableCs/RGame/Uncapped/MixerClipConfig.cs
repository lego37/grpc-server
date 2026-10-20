namespace Uncapped;

[DisplayName("Linear")]
public class MixerClipConfig : BaseClipConfig, IMixerConfig
{
	public LinearMixerTransition MixerClip; //Field offset: 0x20

	public virtual ITransition Transition
	{
		 get { } //Length: 5
	}

	public MixerClipConfig() { }

	public virtual ITransition get_Transition() { }

}

