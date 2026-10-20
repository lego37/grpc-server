namespace SimpleFileBrowser;

public class FileBrowserMovement : MonoBehaviour
{
	private FileBrowser fileBrowser; //Field offset: 0x20
	private RectTransform canvasTR; //Field offset: 0x28
	private Camera canvasCam; //Field offset: 0x30
	[SerializeField]
	private RectTransform window; //Field offset: 0x38
	[SerializeField]
	private RecycledListView listView; //Field offset: 0x40
	private Vector2 initialTouchPos; //Field offset: 0x48
	private Vector2 initialAnchoredPos; //Field offset: 0x50
	private Vector2 initialSizeDelta; //Field offset: 0x58

	public FileBrowserMovement() { }

	public void Initialize(FileBrowser fileBrowser) { }

	public void OnDrag(BaseEventData data) { }

	public void OnDragStarted(BaseEventData data) { }

	public void OnEndDrag(BaseEventData data) { }

	public void OnEndResize(BaseEventData data) { }

	public void OnResize(BaseEventData data) { }

	public void OnResizeStarted(BaseEventData data) { }

}

