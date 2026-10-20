namespace Uncapped;

public interface IClipConfig
{

	public int Layer
	{
		 get { } //Length: 0
	}

	public AvatarMask Mask
	{
		 get { } //Length: 0
	}

	public bool RandomOffset
	{
		 get { } //Length: 0
	}

	public ITransition Transition
	{
		 get { } //Length: 0
	}

	public int get_Layer() { }

	public AvatarMask get_Mask() { }

	public bool get_RandomOffset() { }

	public ITransition get_Transition() { }

}

