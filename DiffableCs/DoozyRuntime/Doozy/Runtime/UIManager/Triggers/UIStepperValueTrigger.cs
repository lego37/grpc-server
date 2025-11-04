namespace Doozy.Runtime.UIManager.Triggers;

public class UIStepperValueTrigger : BaseValueTrigger<UIStepper>
{

	protected virtual float value
	{
		 get { } //Length: 28
	}

	public UIStepperValueTrigger() { }

	protected virtual float get_value() { }

}

