namespace Uncapped.UI;

public class GraphicQualitySettingModel : OptionSettingEnumModel
{

	private Variable GraphicQuality
	{
		private get { } //Length: 33
	}

	public GraphicQualitySettingModel() { }

	public virtual void ApplyChange(int index) { }

	public virtual void CreateModel() { }

	private Variable get_GraphicQuality() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

	public virtual void SubscribeRelatedEvents() { }

	public virtual void UnsubscribeRelatedEvents() { }

}

