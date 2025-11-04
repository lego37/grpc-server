namespace Doozy.Runtime.UIManager.Triggers;

public class ProgressorValueTrigger : BaseValueTrigger<Progressor>
{

	protected virtual float value
	{
		 get { } //Length: 28
	}

	public ProgressorValueTrigger() { }

	protected virtual float get_value() { }

}

