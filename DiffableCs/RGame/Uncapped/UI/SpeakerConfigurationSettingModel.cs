namespace Uncapped.UI;

public class SpeakerConfigurationSettingModel : OptionSettingEnumModel
{
	private String[] _availableConfigSettings; //Field offset: 0x28

	private Variable SpeakerConfiguration
	{
		private get { } //Length: 33
	}

	public SpeakerConfigurationSettingModel() { }

	public virtual void ApplyChange(int index) { }

	public virtual void CreateModel() { }

	private Variable get_SpeakerConfiguration() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

}

