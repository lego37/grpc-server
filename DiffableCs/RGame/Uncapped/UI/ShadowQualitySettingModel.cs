namespace Uncapped.UI;

public class ShadowQualitySettingModel : OptionSettingEnumModel
{

	private Variable ShadowQuality
	{
		private get { } //Length: 33
	}

	public ShadowQualitySettingModel() { }

	public virtual void ApplyChange(int parameter) { }

	public virtual void CreateModel() { }

	private Variable get_ShadowQuality() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

	public virtual void SubscribeRelatedEvents() { }

	public virtual void UnsubscribeRelatedEvents() { }

}

