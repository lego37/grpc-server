namespace Unity.VisualScripting;

public sealed class OnTriggerExit : TriggerEventUnit
{

	protected virtual string hookName
	{
		 get { } //Length: 49
	}

	public virtual Type MessageListenerType
	{
		 get { } //Length: 175
	}

	public OnTriggerExit() { }

	protected virtual string get_hookName() { }

	public virtual Type get_MessageListenerType() { }

}

