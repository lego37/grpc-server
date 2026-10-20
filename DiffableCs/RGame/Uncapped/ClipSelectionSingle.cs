namespace Uncapped;

[DisplayName("Single")]
public class ClipSelectionSingle : ClipSelection
{
	public ClipConfig Clip; //Field offset: 0x10

	public virtual IEnumerable<IClipConfig> ClipConfigs
	{
		 get { } //Length: 218
	}

	public virtual bool HasRandom
	{
		 get { } //Length: 3
	}

	public ClipSelectionSingle() { }

	public virtual IEnumerable<IClipConfig> get_ClipConfigs() { }

	public virtual bool get_HasRandom() { }

	public virtual string ToString() { }

}

