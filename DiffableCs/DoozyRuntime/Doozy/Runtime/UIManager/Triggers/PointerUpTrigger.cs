namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/PointerUp")]
public class PointerUpTrigger : SignalProvider, IPointerUpHandler, IEventSystemHandler
{
	public PointerEventDataEvent OnTrigger; //Field offset: 0x68

	public PointerUpTrigger() { }

	public override void OnPointerUp(PointerEventData eventData) { }

}

