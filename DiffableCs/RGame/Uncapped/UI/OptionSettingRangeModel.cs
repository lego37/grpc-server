namespace Uncapped.UI;

public abstract class OptionSettingRangeModel : OptionSettingModel<Single>
{
	[SerializeField]
	protected float _defaultSliderMinValue; //Field offset: 0x18
	[SerializeField]
	protected float _defaultSliderMaxValue; //Field offset: 0x1C
	[CompilerGenerated]
	private float <OptionSliderMinValue>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private float <OptionSliderMaxValue>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private float <OptionSliderSavedValue>k__BackingField; //Field offset: 0x28

	public float OptionSliderMaxValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float OptionSliderMinValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float OptionSliderSavedValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	protected OptionSettingRangeModel() { }

	[CompilerGenerated]
	public float get_OptionSliderMaxValue() { }

	[CompilerGenerated]
	public float get_OptionSliderMinValue() { }

	[CompilerGenerated]
	public float get_OptionSliderSavedValue() { }

	[CompilerGenerated]
	public void set_OptionSliderMaxValue(float value) { }

	[CompilerGenerated]
	public void set_OptionSliderMinValue(float value) { }

	[CompilerGenerated]
	public void set_OptionSliderSavedValue(float value) { }

}

