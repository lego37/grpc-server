namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Sliders/MinMax Slider")]
[RequireComponent(typeof(RectTransform))]
public class MinMaxSlider : Selectable, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		public PointerEventData eventData; //Field offset: 0x10

		public <>c__DisplayClass53_0() { }

		internal void <OnBeginDrag>b__0(IBeginDragHandler x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		public PointerEventData eventData; //Field offset: 0x10

		public <>c__DisplayClass54_0() { }

		internal void <OnDrag>b__0(IDragHandler x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public PointerEventData eventData; //Field offset: 0x10

		public <>c__DisplayClass55_0() { }

		internal void <OnEndDrag>b__0(IEndDragHandler x) { }

	}

	private enum DragState
	{
		Both = 0,
		Min = 1,
		Max = 2,
	}

	internal class SliderEvent : UnityEvent<Single, Single>
	{

		public SliderEvent() { }

	}

	[Header("UI Controls")]
	[SerializeField]
	private Camera customCamera; //Field offset: 0x100
	[SerializeField]
	private RectTransform sliderBounds; //Field offset: 0x108
	[SerializeField]
	private RectTransform minHandle; //Field offset: 0x110
	[SerializeField]
	private RectTransform maxHandle; //Field offset: 0x118
	[SerializeField]
	private RectTransform middleGraphic; //Field offset: 0x120
	[Header("Display Text (Optional)")]
	[SerializeField]
	private TextMeshProUGUI minText; //Field offset: 0x128
	[SerializeField]
	private TextMeshProUGUI maxText; //Field offset: 0x130
	[SerializeField]
	private string textFormat; //Field offset: 0x138
	[Header("Limits")]
	[SerializeField]
	private float minLimit; //Field offset: 0x140
	[SerializeField]
	private float maxLimit; //Field offset: 0x144
	[Header("Values")]
	public bool wholeNumbers; //Field offset: 0x148
	[SerializeField]
	private float minValue; //Field offset: 0x14C
	[SerializeField]
	private float maxValue; //Field offset: 0x150
	public SliderEvent onValueChanged; //Field offset: 0x158
	private Vector2 dragStartPosition; //Field offset: 0x160
	private float dragStartMinValue01; //Field offset: 0x168
	private float dragStartMaxValue01; //Field offset: 0x16C
	private DragState dragState; //Field offset: 0x170
	private bool passDragEvents; //Field offset: 0x174
	private Camera mainCamera; //Field offset: 0x178
	private Canvas parentCanvas; //Field offset: 0x180
	private bool isOverlayCanvas; //Field offset: 0x188

	public RectTransform MaxHandle
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public TextMeshProUGUI MaxText
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public RectTransform MiddleGraphic
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public RectTransform MinHandle
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public TextMeshProUGUI MinText
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public RectTransform SliderBounds
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public MinMaxValues Values
	{
		 get { } //Length: 39
	}

	public MinMaxSlider() { }

	public RectTransform get_MaxHandle() { }

	public TextMeshProUGUI get_MaxText() { }

	public RectTransform get_MiddleGraphic() { }

	public RectTransform get_MinHandle() { }

	public TextMeshProUGUI get_MinText() { }

	public RectTransform get_SliderBounds() { }

	public MinMaxValues get_Values() { }

	private float GetMaxHandleValue01(RectTransform handle) { }

	private float GetMinHandleValue01(RectTransform handle) { }

	private static float GetPercentage(float min, float max, float input) { }

	private float GetValueOfPointInSliderBounds01(Vector2 position) { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	private void PassDragEvents(Action<T> callback) { }

	private void RefreshSliders() { }

	public void set_MaxHandle(RectTransform value) { }

	public void set_MaxText(TextMeshProUGUI value) { }

	public void set_MiddleGraphic(RectTransform value) { }

	public void set_MinHandle(RectTransform value) { }

	public void set_MinText(TextMeshProUGUI value) { }

	public void set_SliderBounds(RectTransform value) { }

	public void SetLimits(float minLimit, float maxLimit) { }

	private void SetMaxHandleValue01(RectTransform handle, float value01) { }

	private void SetMinHandleValue01(RectTransform handle, float value01) { }

	private void SetSliderAnchors() { }

	public void SetValues(float minValue, float maxValue, bool notify = true) { }

	public void SetValues(float minValue, float maxValue, float minLimit, float maxLimit, bool notify = true) { }

	public void SetValues(MinMaxValues values, bool notify = true) { }

	protected virtual void Start() { }

	private void UpdateMiddleGraphic() { }

	private void UpdateText() { }

}

