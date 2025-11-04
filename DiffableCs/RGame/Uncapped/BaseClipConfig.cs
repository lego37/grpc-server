namespace Uncapped;

public abstract class BaseClipConfig : IClipConfig
{
	public AvatarMask Mask; //Field offset: 0x10
	public int Layer; //Field offset: 0x18
	[Tooltip("Only applies to looping animations. If checked, the animation will pick a random starting point to play from. Useful to prevent animation being identically in sync for all units")]
	public bool RandomOffset; //Field offset: 0x1C

	public abstract ITransition Transition
	{
		 get { } //Length: 0
	}

	private override int Uncapped.IClipConfig.Layer
	{
		private get { } //Length: 4
	}

	private override AvatarMask Uncapped.IClipConfig.Mask
	{
		private get { } //Length: 5
	}

	private override bool Uncapped.IClipConfig.RandomOffset
	{
		private get { } //Length: 5
	}

	protected BaseClipConfig() { }

	public abstract ITransition get_Transition() { }

	private override int Uncapped.IClipConfig.get_Layer() { }

	private override AvatarMask Uncapped.IClipConfig.get_Mask() { }

	private override bool Uncapped.IClipConfig.get_RandomOffset() { }

}

