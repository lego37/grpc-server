namespace Uncapped.UI;

public class AntiAliasingSettingModel : OptionSettingEnumModel
{

	private Variable AntiAliasingMethod
	{
		private get { } //Length: 33
	}

	public AntiAliasingSettingModel() { }

	public virtual void ApplyChange(int index) { }

	public virtual void CreateModel() { }

	private Variable get_AntiAliasingMethod() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

	public virtual void SubscribeRelatedEvents() { }

	public virtual void UnsubscribeRelatedEvents() { }

}

