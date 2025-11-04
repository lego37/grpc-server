namespace Uncapped;

public abstract class UIHighlightBehaviour : MonoBehaviour
{
	protected IHighlightDataProvider _selectionData; //Field offset: 0x20

	protected UIHighlightBehaviour() { }

	public void Init() { }

	protected abstract void OnDisableHighlight() { }

	protected abstract void OnEnableHighlight() { }

	public void Refresh() { }

	public void SetDataProvider(IHighlightDataProvider provider) { }

}

