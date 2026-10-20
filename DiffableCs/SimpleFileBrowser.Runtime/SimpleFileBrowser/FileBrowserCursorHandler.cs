namespace SimpleFileBrowser;

public class FileBrowserCursorHandler : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IBeginDragHandler, IEndDragHandler
{
	[SerializeField]
	private Texture2D resizeCursor; //Field offset: 0x20
	private bool isHovering; //Field offset: 0x28
	private bool isResizing; //Field offset: 0x29

	public FileBrowserCursorHandler() { }

	private void ShowDefaultCursor() { }

	private void ShowResizeCursor() { }

	private override void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(PointerEventData eventData) { }

}

