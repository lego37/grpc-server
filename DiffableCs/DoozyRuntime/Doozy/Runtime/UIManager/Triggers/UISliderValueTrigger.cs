namespace Doozy.Runtime.UIManager.Triggers;

public class UISliderValueTrigger : BaseValueTrigger<UISlider>
{

	protected virtual float value
	{
		 get { } //Length: 42
	}

	public UISliderValueTrigger() { }

	protected virtual float get_value() { }

}

