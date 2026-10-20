namespace Uncapped.UI;

public class TextureQualitySettingModel : OptionSettingEnumModel
{

	private Variable TextureQuality
	{
		private get { } //Length: 33
	}

	public TextureQualitySettingModel() { }

	public virtual void ApplyChange(int parameter) { }

	public virtual void CreateModel() { }

	private Variable get_TextureQuality() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

	public virtual void SubscribeRelatedEvents() { }

	public virtual void UnsubscribeRelatedEvents() { }

}

