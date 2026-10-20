namespace Unity.VisualScripting;

[UnitCategory("Events/GUI")]
[UnitOrder(11)]
public sealed class OnPointerClick : PointerEventUnit
{

	protected virtual string hookName
	{
		 get { } //Length: 49
	}

	public virtual Type MessageListenerType
	{
		 get { } //Length: 175
	}

	public OnPointerClick() { }

	protected virtual string get_hookName() { }

	public virtual Type get_MessageListenerType() { }

}

