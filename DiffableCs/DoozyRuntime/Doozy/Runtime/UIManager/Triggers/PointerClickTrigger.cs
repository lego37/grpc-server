namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/PointerClick")]
public class PointerClickTrigger : SignalProvider, IPointerClickHandler, IEventSystemHandler
{
	public PointerEventDataEvent OnTrigger; //Field offset: 0x68

	public PointerClickTrigger() { }

	public override void OnPointerClick(PointerEventData eventData) { }

}

