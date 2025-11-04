namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Horizontal Scroller")]
[RequireComponent(typeof(ScrollRect))]
public class UIHorizontalScroller : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public UIHorizontalScroller <>4__this; //Field offset: 0x10
		public int index; //Field offset: 0x18

		public <>c__DisplayClass33_0() { }

		internal void <AddListener>b__0() { }

	}

	private Single[] distReposition; //Field offset: 0x20
	private Single[] distance; //Field offset: 0x28
	[SerializeField]
	[Tooltip("desired ScrollRect")]
	private ScrollRect scrollRect; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Elements to populate inside the scroller")]
	private GameObject[] arrayOfElements; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Center display area (position of zoomed content)")]
	private RectTransform center; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Size / spacing of elements")]
	private RectTransform elementSize; //Field offset: 0x48
	[SerializeField]
	[Tooltip("Scale = 1/ (1+distance from center * shrinkage)")]
	private Vector2 elementShrinkage; //Field offset: 0x50
	[SerializeField]
	[Tooltip("Minimum element scale (furthest from center)")]
	private Vector2 minScale; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Select the item to be in center on start. (optional)")]
	private int startingIndex; //Field offset: 0x60
	[SerializeField]
	[Tooltip("Stop scrolling past last element from inertia.")]
	private bool stopMomentumOnEnd; //Field offset: 0x64
	[SerializeField]
	[Tooltip("Set Items out of center to not interactible.")]
	private bool disableUnfocused; //Field offset: 0x65
	[SerializeField]
	[Tooltip("Button to go to the next page. (optional)")]
	private GameObject scrollLeftButton; //Field offset: 0x68
	[SerializeField]
	[Tooltip("Button to go to the previous page. (optional)")]
	private GameObject scrollRightButton; //Field offset: 0x70
	[SerializeField]
	[Tooltip("Event fired when a specific item is clicked, exposes index number of item. (optional)")]
	private UnityEvent<Int32> onButtonClicked; //Field offset: 0x78
	[SerializeField]
	[Tooltip("Event fired when the focused item is Changed. (optional)")]
	private UnityEvent<Int32> onFocusChanged; //Field offset: 0x80
	[CompilerGenerated]
	private int <FocusedElementIndex>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private string <Result>k__BackingField; //Field offset: 0x90

	public RectTransform Center
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public private int FocusedElementIndex
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private string Result
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public RectTransform ScrollingPanel
	{
		 get { } //Length: 27
	}

	public UIHorizontalScroller(RectTransform center, RectTransform elementSize, ScrollRect scrollRect, GameObject[] arrayOfElements) { }

	public UIHorizontalScroller() { }

	[CompilerGenerated]
	private void <Start>b__31_0() { }

	[CompilerGenerated]
	private void <Start>b__31_1() { }

	private void AddListener(GameObject button, int index) { }

	public void Awake() { }

	public RectTransform get_Center() { }

	[CompilerGenerated]
	public int get_FocusedElementIndex() { }

	[CompilerGenerated]
	public string get_Result() { }

	public RectTransform get_ScrollingPanel() { }

	private void ScrollingElements() { }

	public void ScrollLeft() { }

	public void ScrollRight() { }

	public void set_Center(RectTransform value) { }

	[CompilerGenerated]
	private void set_FocusedElementIndex(int value) { }

	[CompilerGenerated]
	private void set_Result(string value) { }

	public void SnapToElement(int element) { }

	public void Start() { }

	public void Update() { }

	public void UpdateChildren(int startingIndex = -1, GameObject[] arrayOfElements = null) { }

}

