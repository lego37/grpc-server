namespace Uncapped.UI;

public class UIEventConfigList
{
	[SerializeReference]
	private IUIEventConfig[] _responses; //Field offset: 0x10

	public UIEventConfigList() { }

	public void Trigger(UIEventContextData eventContext) { }

}

