namespace Uncapped.UI;

public class MeshQualitySettingModel : OptionSettingEnumModel
{

	private Variable LevelofDetail
	{
		private get { } //Length: 33
	}

	public MeshQualitySettingModel() { }

	public virtual void ApplyChange(int index) { }

	public virtual void CreateModel() { }

	private Variable get_LevelofDetail() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

	public virtual void SubscribeRelatedEvents() { }

	public virtual void UnsubscribeRelatedEvents() { }

}

