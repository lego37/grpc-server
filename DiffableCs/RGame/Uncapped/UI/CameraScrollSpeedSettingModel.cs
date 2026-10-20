namespace Uncapped.UI;

public class CameraScrollSpeedSettingModel : OptionSettingRangeModel
{
	[SerializeField]
	private float _scrollSpeedMinValue; //Field offset: 0x30
	[SerializeField]
	private float _scrollSpeedMaxValue; //Field offset: 0x34
	[SerializeField]
	private float _scrollSpeedDefaultValue; //Field offset: 0x38

	public CameraScrollSpeedSettingModel() { }

	public virtual void ApplyChange(float parameter) { }

	public virtual void CreateModel() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

}

