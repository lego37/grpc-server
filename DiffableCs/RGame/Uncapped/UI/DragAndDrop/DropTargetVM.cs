namespace Uncapped.UI.DragAndDrop;

[RequireComponent(typeof(RectTransform))]
public sealed class DropTargetVM : ViewModel
{
	[SerializeField]
	private ViewModel _payloadViewModel; //Field offset: 0x50
	private bool _isDragPreviewOverlapping; //Field offset: 0x58

	public bool IsDragPreviewOverlapping
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public object Payload
	{
		 get { } //Length: 27
	}

	public DropTargetVM() { }

	public bool get_IsDragPreviewOverlapping() { }

	public object get_Payload() { }

	public virtual void Release() { }

	public void set_IsDragPreviewOverlapping(bool value) { }

}

