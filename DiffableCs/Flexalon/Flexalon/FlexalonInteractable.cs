namespace Flexalon;

[AddComponentMenu("Flexalon/Flexalon Interactable")]
[DisallowMultipleComponent]
[HelpURL("https://www.flexalon.com/docs/interactable")]
public class FlexalonInteractable : MonoBehaviour
{
	internal class InteractableEvent : UnityEvent<FlexalonInteractable>
	{

		public InteractableEvent() { }

	}

	internal enum InteractableState
	{
		Init = 0,
		Hovering = 1,
		Selecting = 2,
		Dragging = 3,
	}

	internal enum RestrictionType
	{
		None = 0,
		Plane = 1,
		Line = 2,
	}

	private static List<FlexalonInteractable> _hoveredObjects; //Field offset: 0x0
	private static List<FlexalonInteractable> _selectedObjects; //Field offset: 0x8
	private static FlexalonRaycaster _raycaster; //Field offset: 0x10
	[SerializeField]
	private bool _clickable; //Field offset: 0x20
	[SerializeField]
	private float _maxClickTime; //Field offset: 0x24
	[SerializeField]
	private bool _draggable; //Field offset: 0x28
	[SerializeField]
	private float _interpolationSpeed; //Field offset: 0x2C
	[SerializeField]
	private float _insertRadius; //Field offset: 0x30
	[SerializeField]
	private RestrictionType _restriction; //Field offset: 0x34
	[SerializeField]
	private Vector3 _planeNormal; //Field offset: 0x38
	[SerializeField]
	private Vector3 _lineDirection; //Field offset: 0x44
	[SerializeField]
	private bool _localSpaceRestriction; //Field offset: 0x50
	[SerializeField]
	private Vector3 _holdOffset; //Field offset: 0x54
	[SerializeField]
	private bool _localSpaceOffset; //Field offset: 0x60
	[SerializeField]
	private bool _rotateOnDrag; //Field offset: 0x61
	[SerializeField]
	private Quaternion _holdRotation; //Field offset: 0x64
	[SerializeField]
	private bool _localSpaceRotation; //Field offset: 0x74
	[SerializeField]
	private bool _hideCursor; //Field offset: 0x75
	[SerializeField]
	private GameObject _handle; //Field offset: 0x78
	[Obsolete("Use Handle instead.")]
	[SerializeField]
	private Collider _collider; //Field offset: 0x80
	[SerializeField]
	private Collider _bounds; //Field offset: 0x88
	[SerializeField]
	private LayerMask _layerMask; //Field offset: 0x90
	[SerializeField]
	private InteractableEvent _clicked; //Field offset: 0x98
	[SerializeField]
	private InteractableEvent _hoverStart; //Field offset: 0xA0
	[SerializeField]
	private InteractableEvent _hoverEnd; //Field offset: 0xA8
	[SerializeField]
	private InteractableEvent _selectStart; //Field offset: 0xB0
	[SerializeField]
	private InteractableEvent _selectEnd; //Field offset: 0xB8
	[SerializeField]
	private InteractableEvent _dragStart; //Field offset: 0xC0
	[SerializeField]
	private InteractableEvent _dragEnd; //Field offset: 0xC8
	private Vector3 _target; //Field offset: 0xD0
	private Vector3 _lastTarget; //Field offset: 0xDC
	private float _distance; //Field offset: 0xE8
	private GameObject _placeholder; //Field offset: 0xF0
	private Vector3 _startPosition; //Field offset: 0xF8
	private int _startSiblingIndex; //Field offset: 0x104
	private Plane _plane; //Field offset: 0x108
	private Transform _localSpace; //Field offset: 0x118
	private Transform _lastValidLocalSpace; //Field offset: 0x120
	private float _selectTime; //Field offset: 0x128
	private Vector3 _clickOffset; //Field offset: 0x12C
	private InputProvider _inputProvider; //Field offset: 0x138
	private FlexalonNode _node; //Field offset: 0x140
	private bool _wasActive; //Field offset: 0x148
	private Canvas _canvas; //Field offset: 0x150
	private InteractableState _state; //Field offset: 0x158

	internal bool _showAllDragProperties
	{
		internal get { } //Length: 90
	}

	public Collider Bounds
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	internal Canvas Canvas
	{
		internal get { } //Length: 8
	}

	public bool Clickable
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public InteractableEvent Clicked
	{
		 get { } //Length: 8
	}

	public InteractableEvent DragEnd
	{
		 get { } //Length: 8
	}

	public bool Draggable
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public InteractableEvent DragStart
	{
		 get { } //Length: 8
	}

	public GameObject Handle
	{
		 get { } //Length: 5
		 set { } //Length: 393
	}

	public bool HideCursor
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public Vector3 HoldOffset
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Quaternion HoldRotation
	{
		 get { } //Length: 11
		 set { } //Length: 12
	}

	public static FlexalonInteractable HoveredObject
	{
		 get { } //Length: 212
	}

	public static List<FlexalonInteractable> HoveredObjects
	{
		 get { } //Length: 83
	}

	public InteractableEvent HoverEnd
	{
		 get { } //Length: 8
	}

	public InteractableEvent HoverStart
	{
		 get { } //Length: 8
	}

	public float InsertRadius
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float InterpolationSpeed
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public LayerMask LayerMask
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public Vector3 LineDirection
	{
		 get { } //Length: 19
		 set { } //Length: 23
	}

	public bool LocalSpaceOffset
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool LocalSpaceRestriction
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool LocalSpaceRotation
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public float MaxClickTime
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public Vector3 PlaneNormal
	{
		 get { } //Length: 19
		 set { } //Length: 23
	}

	public RestrictionType Restriction
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool RotateOnDrag
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public static FlexalonInteractable SelectedObject
	{
		 get { } //Length: 214
	}

	public static List<FlexalonInteractable> SelectedObjects
	{
		 get { } //Length: 84
	}

	public InteractableEvent SelectEnd
	{
		 get { } //Length: 8
	}

	public InteractableEvent SelectStart
	{
		 get { } //Length: 8
	}

	public InteractableState State
	{
		 get { } //Length: 7
	}

	private static FlexalonInteractable() { }

	public FlexalonInteractable() { }

	private void AddToLayout(FlexalonDragTarget currentDragTarget, FlexalonDragTarget newDragTarget, Transform nearestChild) { }

	private void Awake() { }

	private bool CanAdd(FlexalonDragTarget currentDragTarget, FlexalonDragTarget dragTarget) { }

	private bool CanLeave(FlexalonDragTarget dragTarget) { }

	private static bool ClosestPointOnTwoLines(Vector3 p0, Vector3 v0, Vector3 p1, Vector3 v1, out Vector3 closestPointLine2) { }

	private void FixedUpdate() { }

	internal bool get__showAllDragProperties() { }

	public Collider get_Bounds() { }

	internal Canvas get_Canvas() { }

	public bool get_Clickable() { }

	public InteractableEvent get_Clicked() { }

	public InteractableEvent get_DragEnd() { }

	public bool get_Draggable() { }

	public InteractableEvent get_DragStart() { }

	public GameObject get_Handle() { }

	public bool get_HideCursor() { }

	public Vector3 get_HoldOffset() { }

	public Quaternion get_HoldRotation() { }

	public static FlexalonInteractable get_HoveredObject() { }

	public static List<FlexalonInteractable> get_HoveredObjects() { }

	public InteractableEvent get_HoverEnd() { }

	public InteractableEvent get_HoverStart() { }

	public float get_InsertRadius() { }

	public float get_InterpolationSpeed() { }

	public LayerMask get_LayerMask() { }

	public Vector3 get_LineDirection() { }

	public bool get_LocalSpaceOffset() { }

	public bool get_LocalSpaceRestriction() { }

	public bool get_LocalSpaceRotation() { }

	public float get_MaxClickTime() { }

	public Vector3 get_PlaneNormal() { }

	public RestrictionType get_Restriction() { }

	public bool get_RotateOnDrag() { }

	public static FlexalonInteractable get_SelectedObject() { }

	public static List<FlexalonInteractable> get_SelectedObjects() { }

	public InteractableEvent get_SelectEnd() { }

	public InteractableEvent get_SelectStart() { }

	public InteractableState get_State() { }

	private InputProvider GetInputProvider() { }

	private void GetInsertPositionAndRadius(FlexalonNode node, Vector3 target, out Vector3 position, out float radius) { }

	private void MovePlaceholder(Transform newParent, int siblingIndex = 0) { }

	private void OnDisable() { }

	private void OnDragEnd() { }

	private void OnDragMove(InputMode inputMode, Ray ray) { }

	private void OnDragStart(InputMode inputMode, Ray ray) { }

	private void OnDrawGizmosSelected() { }

	private void OnEnable() { }

	private void OnHoverEnd() { }

	private void OnHoverStart() { }

	private void OnSelectEnd() { }

	private void OnSelectStart() { }

	private void OnValidate() { }

	public void set_Bounds(Collider value) { }

	public void set_Clickable(bool value) { }

	public void set_Draggable(bool value) { }

	public void set_Handle(GameObject value) { }

	public void set_HideCursor(bool value) { }

	public void set_HoldOffset(Vector3 value) { }

	public void set_HoldRotation(Quaternion value) { }

	public void set_InsertRadius(float value) { }

	public void set_InterpolationSpeed(float value) { }

	public void set_LayerMask(LayerMask value) { }

	public void set_LineDirection(Vector3 value) { }

	public void set_LocalSpaceOffset(bool value) { }

	public void set_LocalSpaceRestriction(bool value) { }

	public void set_LocalSpaceRotation(bool value) { }

	public void set_MaxClickTime(float value) { }

	public void set_PlaneNormal(Vector3 value) { }

	public void set_Restriction(RestrictionType value) { }

	public void set_RotateOnDrag(bool value) { }

	private void SetState(InteractableState state) { }

	private bool TryFindNearestChild(FlexalonDragTarget dragTarget, out Transform nearestChild, out float distanceSquared) { }

	private bool TryFindNearestDragTarget(FlexalonDragTarget currentDragTarget, out FlexalonDragTarget dragTarget, out Transform nearestChild) { }

	private void Update() { }

	internal void UpdateCanvas() { }

	private void UpdateObjectPosition() { }

	private void UpdateState(InputMode inputMode, Ray ray, bool isHit, bool isActive, bool becameActive) { }

	private void UpdateTarget(Ray ray) { }

}

