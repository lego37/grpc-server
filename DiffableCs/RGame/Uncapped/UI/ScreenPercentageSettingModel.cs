namespace Uncapped.UI;

public class ScreenPercentageSettingModel : OptionSettingEnumModel
{
	private static readonly Int32[] AvailableScreenPercentages; //Field offset: 0x0

	private static ScreenPercentageSettingModel() { }

	public ScreenPercentageSettingModel() { }

	public virtual void ApplyChange(int dropdownIndex) { }

	public virtual void CreateModel() { }

	public virtual void LoadSetting() { }

	private int ReadScreenPercentageVariable() { }

	public virtual void ResetSetting() { }

	private ScreenPercentageEnum ToScreenPercentageEnum(int screenPercentage) { }

}

