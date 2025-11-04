namespace Uncapped.UI;

public class CursorSizeSettingModel : OptionSettingRangeModel
{
	[SerializeField]
	private float _cursorSizeMinValue; //Field offset: 0x30
	[SerializeField]
	private float _cursorSizeMaxValue; //Field offset: 0x34

	private Variable CursorScale
	{
		private get { } //Length: 33
	}

	private float DefaultCursorSize
	{
		private get { } //Length: 19
	}

	public CursorSizeSettingModel() { }

	public virtual void ApplyChange(float value) { }

	public virtual void CreateModel() { }

	private Variable get_CursorScale() { }

	private float get_DefaultCursorSize() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

}

