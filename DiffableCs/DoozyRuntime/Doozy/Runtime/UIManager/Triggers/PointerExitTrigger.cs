namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/PointerExit")]
public class PointerExitTrigger : SignalProvider, IPointerExitHandler, IEventSystemHandler
{
	public PointerEventDataEvent OnTrigger; //Field offset: 0x68

	public PointerExitTrigger() { }

	public override void OnPointerExit(PointerEventData eventData) { }

}

