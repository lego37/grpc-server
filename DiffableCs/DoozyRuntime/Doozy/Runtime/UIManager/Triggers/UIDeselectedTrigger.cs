namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/UIDeselected")]
public class UIDeselectedTrigger : SignalProvider, IDeselectHandler, IEventSystemHandler
{
	public BaseEventDataEvent OnTrigger; //Field offset: 0x68

	public UIDeselectedTrigger() { }

	public override void OnDeselect(BaseEventData eventData) { }

}

