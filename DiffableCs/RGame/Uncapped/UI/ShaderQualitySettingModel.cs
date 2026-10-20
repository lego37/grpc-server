namespace Uncapped.UI;

public class ShaderQualitySettingModel : OptionSettingEnumModel
{

	private Variable ShaderQuality
	{
		private get { } //Length: 33
	}

	public ShaderQualitySettingModel() { }

	public virtual void ApplyChange(int parameter) { }

	public virtual void CreateModel() { }

	private Variable get_ShaderQuality() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

	public virtual void SubscribeRelatedEvents() { }

	public virtual void UnsubscribeRelatedEvents() { }

}

