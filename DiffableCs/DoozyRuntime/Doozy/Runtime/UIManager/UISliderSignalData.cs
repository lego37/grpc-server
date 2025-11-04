namespace Doozy.Runtime.UIManager;

public struct UISliderSignalData
{
	[CompilerGenerated]
	private string <sliderCategory>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <sliderName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private SliderState <sliderState>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private UISlider <slider>k__BackingField; //Field offset: 0x18

	public private UISlider slider
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string sliderCategory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string sliderName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private SliderState sliderState
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public UISliderSignalData(string sliderCategory, string sliderName, SliderState sliderState, UISlider slider = null) { }

	[CompilerGenerated]
	[IsReadOnly]
	public UISlider get_slider() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_sliderCategory() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_sliderName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public SliderState get_sliderState() { }

	[CompilerGenerated]
	private void set_slider(UISlider value) { }

	[CompilerGenerated]
	private void set_sliderCategory(string value) { }

	[CompilerGenerated]
	private void set_sliderName(string value) { }

	[CompilerGenerated]
	private void set_sliderState(SliderState value) { }

	public virtual string ToString() { }

}

