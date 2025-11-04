namespace Uncapped;

[DisplayName("Mixer")]
public class ClipSelectionSingleMixer : ClipSelection
{
	[SerializeReference]
	public IMixerConfig Clip; //Field offset: 0x10

	public virtual IEnumerable<IClipConfig> ClipConfigs
	{
		 get { } //Length: 266
	}

	public virtual bool HasRandom
	{
		 get { } //Length: 3
	}

	public ClipSelectionSingleMixer() { }

	public virtual IEnumerable<IClipConfig> get_ClipConfigs() { }

	public virtual bool get_HasRandom() { }

	public virtual string ToString() { }

}

