namespace Uncapped.UI;

public class UIUnityCallbackEventConfig : IUIEventConfig
{
	[SerializeField]
	private UnityEvent _callback; //Field offset: 0x10

	public UIUnityCallbackEventConfig() { }

	private override void Uncapped.UI.IUIEventConfig.Trigger(UIEventContextData eventContext) { }

}

