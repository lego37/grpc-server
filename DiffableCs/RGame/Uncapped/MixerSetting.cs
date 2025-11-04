namespace Uncapped;

public class MixerSetting
{
	public string MixerNameSetting; //Field offset: 0x10
	[FormerlySerializedAs("value")]
	public float Value; //Field offset: 0x18

	public MixerSetting() { }

}

