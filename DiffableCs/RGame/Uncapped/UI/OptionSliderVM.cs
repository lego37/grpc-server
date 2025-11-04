namespace Uncapped.UI;

public class OptionSliderVM : OptionSettingVM<OptionSettingRangeModel>
{
	private float _minValueOptionSlider; //Field offset: 0x78
	private float _maxValueOptionSlider; //Field offset: 0x7C
	private float _currentValueOptionSlider; //Field offset: 0x80

	public private float CurrentValueOptionSlider
	{
		 get { } //Length: 9
		private set { } //Length: 137
	}

	public private float MaxValueOptionSlider
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public private float MinValueOptionSlider
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public OptionSliderVM() { }

	public float get_CurrentValueOptionSlider() { }

	public float get_MaxValueOptionSlider() { }

	public float get_MinValueOptionSlider() { }

	public void OnSettingChanged(float value) { }

	protected virtual void RefreshViewModel() { }

	private void set_CurrentValueOptionSlider(float value) { }

	private void set_MaxValueOptionSlider(float value) { }

	private void set_MinValueOptionSlider(float value) { }

}

