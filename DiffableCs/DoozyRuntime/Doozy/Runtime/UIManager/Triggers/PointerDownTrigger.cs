namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/PointerDown")]
public class PointerDownTrigger : SignalProvider, IPointerDownHandler, IEventSystemHandler
{
	public PointerEventDataEvent OnTrigger; //Field offset: 0x68

	public PointerDownTrigger() { }

	public override void OnPointerDown(PointerEventData eventData) { }

}

