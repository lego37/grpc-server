namespace Uncapped.UI.DragAndDrop;

public sealed class DragAndDropVM : ViewModel, IInjectMenuDependencies
{
	private bool _isDragging; //Field offset: 0x50
	private bool _isDragOverlappingDropTarget; //Field offset: 0x51
	private List<DraggableVM> _allDraggables; //Field offset: 0x58
	private List<DraggableVM> _dynamicDraggables; //Field offset: 0x60
	[FormerlySerializedAs("_draggables")]
	[SerializeField]
	private List<DraggableVM> _bakedDraggables; //Field offset: 0x68
	private List<DropTargetVM> _allDropTargets; //Field offset: 0x70
	[FormerlySerializedAs("_dropTargets")]
	[SerializeField]
	private List<DropTargetVM> _bakedDropTargets; //Field offset: 0x78
	[SerializeField]
	private IntKey<UIPrefabType> _dragPreviewPrefab; //Field offset: 0x80
	private IUIObjectPool _uiPool; //Field offset: 0x88
	private SignalRouter _signalRouter; //Field offset: 0x90
	private DragPreviewVM _currentDragPreview; //Field offset: 0x98
	private DropTargetVM _overlappingDropTarget; //Field offset: 0xA0
	private Vector3 _dragOffsetFromPointer; //Field offset: 0xA8
	public Action<DragPreviewVM> DragStarted; //Field offset: 0xB8
	public Action<DragPreviewVM, DropTargetVM> DragAndDropCompleted; //Field offset: 0xC0
	public Action<DragPreviewVM> DragCancelled; //Field offset: 0xC8

	public private bool IsDragging
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool IsDragOverlappingDropTarget
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public DragAndDropVM() { }

	private DropTargetVM FindOverlappingDropTarget() { }

	public bool get_IsDragging() { }

	public bool get_IsDragOverlappingDropTarget() { }

	public virtual void Initialize() { }

	private void OnBeginDrag(DraggableVM draggableVM, PointerEventData pointerEventData) { }

	private void OnEndDrag(DraggableVM draggableVM, PointerEventData pointerEventData) { }

	private void OnMoveDrag(DraggableVM draggableVM, PointerEventData pointerEventData) { }

	private void RegisterDraggables(List<DraggableVM> draggableVMs) { }

	public virtual void Release() { }

	private void set_IsDragging(bool value) { }

	private void set_IsDragOverlappingDropTarget(bool value) { }

	public void SetDynamicDraggables(List<DraggableVM> dynamicDraggables) { }

	public void SetDynamicDropTargets(List<DropTargetVM> dropTargets) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void UnregisterDraggables(List<DraggableVM> draggables) { }

	private void UpdateDragPreviewPosition(Vector3 pointerPosition) { }

	private void UpdateDropTargetsHoverState() { }

}

