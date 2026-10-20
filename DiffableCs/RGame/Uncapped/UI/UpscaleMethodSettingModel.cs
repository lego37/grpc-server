namespace Uncapped.UI;

public class UpscaleMethodSettingModel : OptionSettingEnumModel
{
	private static readonly Enum[] NvidiaPlatformMethods; //Field offset: 0x0
	private static readonly Enum[] NonNvidiaPlatformMethods; //Field offset: 0x8

	private Variable UpscalingMethod
	{
		private get { } //Length: 33
	}

	private static UpscaleMethodSettingModel() { }

	public UpscaleMethodSettingModel() { }

	public virtual void ApplyChange(int index) { }

	private void ApplyVendorSpecificWhiteList() { }

	public virtual void CreateModel() { }

	private Variable get_UpscalingMethod() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

}

