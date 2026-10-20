namespace Uncapped.UI;

public class VSyncSettingModel : OptionSettingEnumModel
{

	public VSyncSettingModel() { }

	public virtual void ApplyChange(int index) { }

	public virtual void CreateModel() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

}

