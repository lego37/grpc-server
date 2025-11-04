namespace Uncapped.UI;

public class MouseSensitivitySettingModel : OptionSettingRangeModel
{
	[SerializeField]
	private float _mouseSensitivityMinValue; //Field offset: 0x30
	[SerializeField]
	private float _mouseSensitivityMaxValue; //Field offset: 0x34

	private float DefaultCursorSpeed
	{
		private get { } //Length: 80
	}

	private Variable MouseSensitivity
	{
		private get { } //Length: 33
	}

	public MouseSensitivitySettingModel() { }

	public virtual void ApplyChange(float parameter) { }

	public virtual void CreateModel() { }

	private float get_DefaultCursorSpeed() { }

	private Variable get_MouseSensitivity() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

}

