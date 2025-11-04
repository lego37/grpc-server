namespace Uncapped.UI.DragAndDrop;

public sealed class DraggableVM : ViewModel, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[CompilerGenerated]
	[SerializeField]
	private bool <DragPreviewCenterMousePosition>k__BackingField; //Field offset: 0x50
	[SerializeField]
	private ViewModel _payloadViewModel; //Field offset: 0x58
	private bool _isDragging; //Field offset: 0x60
	private bool _isOverlappingDropTarget; //Field offset: 0x61
	private bool _canDrag; //Field offset: 0x62
	public Action<DraggableVM, PointerEventData> BeginDrag; //Field offset: 0x68
	public Action<DraggableVM, PointerEventData> MoveDrag; //Field offset: 0x70
	public Action<DraggableVM, PointerEventData> EndDrag; //Field offset: 0x78

	public bool CanDrag
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	[Tooltip("Enable this option if you want the drag preview to center to center on the mouse position, instead of the mouse delta from the original position dragged from (ex. usually for when the drag preview doesn't match the draggable sizing)")]
	public private bool DragPreviewCenterMousePosition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsDragging
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public bool IsOverlappingDropTarget
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public object Payload
	{
		 get { } //Length: 27
	}

	public DraggableVM() { }

	public bool get_CanDrag() { }

	[CompilerGenerated]
	public bool get_DragPreviewCenterMousePosition() { }

	public bool get_IsDragging() { }

	public bool get_IsOverlappingDropTarget() { }

	public object get_Payload() { }

	public virtual void Release() { }

	public void set_CanDrag(bool value) { }

	[CompilerGenerated]
	private void set_DragPreviewCenterMousePosition(bool value) { }

	private void set_IsDragging(bool value) { }

	public void set_IsOverlappingDropTarget(bool value) { }

	private override void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(PointerEventData eventData) { }

}

