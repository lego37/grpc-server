namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/PointerRightClick")]
public class PointerRightClickTrigger : SignalProvider, IPointerClickHandler, IEventSystemHandler
{
	public PointerEventDataEvent OnTrigger; //Field offset: 0x68

	public PointerRightClickTrigger() { }

	public override void OnPointerClick(PointerEventData eventData) { }

}

