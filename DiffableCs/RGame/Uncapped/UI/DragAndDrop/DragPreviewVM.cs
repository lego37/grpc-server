namespace Uncapped.UI.DragAndDrop;

[RequireComponent(typeof(RectTransform))]
public sealed class DragPreviewVM : ViewModel
{
	[SerializeField]
	private ViewModel _payloadViewModel; //Field offset: 0x50
	private bool _isOverlappingDropTarget; //Field offset: 0x58

	public bool IsOverlappingDropTarget
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public object Payload
	{
		 get { } //Length: 27
	}

	public DragPreviewVM() { }

	public bool get_IsOverlappingDropTarget() { }

	public object get_Payload() { }

	public void PreviewDraggable(DraggableVM draggable) { }

	public virtual void Release() { }

	public void set_IsOverlappingDropTarget(bool value) { }

}

