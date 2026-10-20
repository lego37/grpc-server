namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/PointerLeftClick")]
public class PointerLeftClickTrigger : SignalProvider, IPointerClickHandler, IEventSystemHandler
{
	public PointerEventDataEvent OnTrigger; //Field offset: 0x68

	public PointerLeftClickTrigger() { }

	public override void OnPointerClick(PointerEventData eventData) { }

}

