namespace Unity.VisualScripting;

public sealed class OnCollisionExit : CollisionEventUnit
{

	protected virtual string hookName
	{
		 get { } //Length: 49
	}

	public virtual Type MessageListenerType
	{
		 get { } //Length: 175
	}

	public OnCollisionExit() { }

	protected virtual string get_hookName() { }

	public virtual Type get_MessageListenerType() { }

}

