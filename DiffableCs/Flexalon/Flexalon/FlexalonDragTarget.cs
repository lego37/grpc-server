namespace Flexalon;

[AddComponentMenu("Flexalon/Flexalon Drag Target")]
[DisallowMultipleComponent]
[HelpURL("https://www.flexalon.com/docs/dragging")]
public class FlexalonDragTarget : MonoBehaviour
{
	private static HashSet<FlexalonDragTarget> _dragTargets; //Field offset: 0x0
	[SerializeField]
	private bool _canRemoveObjects; //Field offset: 0x20
	[SerializeField]
	private bool _canAddObjects; //Field offset: 0x21
	[SerializeField]
	private int _minObjects; //Field offset: 0x24
	[SerializeField]
	private int _maxObjects; //Field offset: 0x28
	[SerializeField]
	private Vector3 _margin; //Field offset: 0x2C
	private FlexalonNode _node; //Field offset: 0x38

	public bool CanAddObjects
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool CanRemoveObjects
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public static IReadOnlyCollection<FlexalonDragTarget> DragTargets
	{
		 get { } //Length: 83
	}

	public Vector3 Margin
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public int MaxObjects
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int MinObjects
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static FlexalonDragTarget() { }

	public FlexalonDragTarget() { }

	public bool get_CanAddObjects() { }

	public bool get_CanRemoveObjects() { }

	public static IReadOnlyCollection<FlexalonDragTarget> get_DragTargets() { }

	public Vector3 get_Margin() { }

	public int get_MaxObjects() { }

	public int get_MinObjects() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal bool OverlapsSphere(Vector3 position, float radius) { }

	public void set_CanAddObjects(bool value) { }

	public void set_CanRemoveObjects(bool value) { }

	public void set_Margin(Vector3 value) { }

	public void set_MaxObjects(int value) { }

	public void set_MinObjects(int value) { }

}

