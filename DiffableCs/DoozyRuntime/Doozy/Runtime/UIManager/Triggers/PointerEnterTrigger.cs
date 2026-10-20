namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/PointerEnter")]
public class PointerEnterTrigger : SignalProvider, IPointerEnterHandler, IEventSystemHandler
{
	public PointerEventDataEvent OnTrigger; //Field offset: 0x68

	public PointerEnterTrigger() { }

	public override void OnPointerEnter(PointerEventData eventData) { }

}

