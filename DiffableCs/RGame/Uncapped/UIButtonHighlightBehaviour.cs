namespace Uncapped;

public class UIButtonHighlightBehaviour : UIHighlightBehaviour
{
	[SerializeField]
	private GameObject _highlighter; //Field offset: 0x28

	public UIButtonHighlightBehaviour() { }

	protected virtual void OnDisableHighlight() { }

	protected virtual void OnEnableHighlight() { }

}

