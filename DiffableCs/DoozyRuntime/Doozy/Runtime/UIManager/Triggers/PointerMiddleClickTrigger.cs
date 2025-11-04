namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/PointerMiddleClick")]
public class PointerMiddleClickTrigger : SignalProvider, IPointerClickHandler, IEventSystemHandler
{
	public PointerEventDataEvent OnTrigger; //Field offset: 0x68

	public PointerMiddleClickTrigger() { }

	public override void OnPointerClick(PointerEventData eventData) { }

}

