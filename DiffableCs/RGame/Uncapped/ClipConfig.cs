namespace Uncapped;

public class ClipConfig : BaseClipConfig
{
	public ClipTransition Clip; //Field offset: 0x20

	public virtual ITransition Transition
	{
		 get { } //Length: 5
	}

	public ClipConfig() { }

	public virtual ITransition get_Transition() { }

	public virtual string ToString() { }

}

