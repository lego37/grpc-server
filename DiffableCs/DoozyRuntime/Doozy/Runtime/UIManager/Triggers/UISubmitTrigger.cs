namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/UISubmit")]
public class UISubmitTrigger : SignalProvider, ISubmitHandler, IEventSystemHandler
{
	public BaseEventDataEvent OnTrigger; //Field offset: 0x68

	public UISubmitTrigger() { }

	public override void OnSubmit(BaseEventData eventData) { }

}

