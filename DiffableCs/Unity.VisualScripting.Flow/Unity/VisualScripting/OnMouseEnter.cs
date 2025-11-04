namespace Unity.VisualScripting;

[UnitCategory("Events/Input")]
public sealed class OnMouseEnter : GameObjectEventUnit<EmptyEventArgs>, IMouseEventUnit
{

	protected virtual string hookName
	{
		 get { } //Length: 49
	}

	public virtual Type MessageListenerType
	{
		 get { } //Length: 175
	}

	public OnMouseEnter() { }

	protected virtual string get_hookName() { }

	public virtual Type get_MessageListenerType() { }

}

