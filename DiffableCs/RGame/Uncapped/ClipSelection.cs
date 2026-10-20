namespace Uncapped;

public abstract class ClipSelection
{

	public abstract IEnumerable<IClipConfig> ClipConfigs
	{
		 get { } //Length: 0
	}

	public abstract bool HasRandom
	{
		 get { } //Length: 0
	}

	protected ClipSelection() { }

	public abstract IEnumerable<IClipConfig> get_ClipConfigs() { }

	public abstract bool get_HasRandom() { }

}

