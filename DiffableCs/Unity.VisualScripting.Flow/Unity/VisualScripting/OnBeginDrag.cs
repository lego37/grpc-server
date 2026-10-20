namespace Unity.VisualScripting;

[TypeIcon(typeof(OnDrag))]
[UnitCategory("Events/GUI")]
[UnitOrder(16)]
public sealed class OnBeginDrag : PointerEventUnit
{

	protected virtual string hookName
	{
		 get { } //Length: 49
	}

	public virtual Type MessageListenerType
	{
		 get { } //Length: 175
	}

	public OnBeginDrag() { }

	protected virtual string get_hookName() { }

	public virtual Type get_MessageListenerType() { }

}

