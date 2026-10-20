namespace Uncapped.UI;

public class UICanvasOverride : MonoBehaviour
{
	private Canvas _canvas; //Field offset: 0x20
	private GraphicRaycaster _graphicRaycaster; //Field offset: 0x28
	[SerializeField]
	private int _sortingOrder; //Field offset: 0x30
	[SerializeField]
	private AdditionalCanvasShaderChannels _additionalCanvasShaderChannels; //Field offset: 0x34
	[SerializeField]
	private LayerMask _blockingMask; //Field offset: 0x38

	public UICanvasOverride() { }

	protected void LateUpdate() { }

	public void UpdateCanvas(bool addCanvas) { }

}

