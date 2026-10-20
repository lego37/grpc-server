namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/UISelected")]
public class UISelectedTrigger : SignalProvider, ISelectHandler, IEventSystemHandler
{
	public BaseEventDataEvent OnTrigger; //Field offset: 0x68

	public UISelectedTrigger() { }

	public override void OnSelect(BaseEventData eventData) { }

}

