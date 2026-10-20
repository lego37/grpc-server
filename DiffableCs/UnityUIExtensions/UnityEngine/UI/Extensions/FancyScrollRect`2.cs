namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof(Scroller))]
public abstract class FancyScrollRect : FancyScrollView<TItemData, TContext>
{
	[SerializeField]
	protected float reuseCellMarginCount; //Field offset: 0x0
	[SerializeField]
	protected float paddingHead; //Field offset: 0x0
	[SerializeField]
	protected float paddingTail; //Field offset: 0x0
	[SerializeField]
	protected float spacing; //Field offset: 0x0
	private Scroller cachedScroller; //Field offset: 0x0

	protected abstract float CellSize
	{
		 get { } //Length: 0
	}

	private float MaxScrollPosition
	{
		private get { } //Length: 309
	}

	private float PaddingHeadLength
	{
		private get { } //Length: 88
	}

	protected override bool Scrollable
	{
		 get { } //Length: 37
	}

	protected Scroller Scroller
	{
		 get { } //Length: 159
	}

	private float ScrollLength
	{
		private get { } //Length: 35
	}

	private float ViewportLength
	{
		private get { } //Length: 48
	}

	protected FancyScrollRect`2() { }

	[CompilerGenerated]
	private ValueTuple<Single, Single> <Initialize>b__19_0() { }

	protected void AdjustCellIntervalAndScrollOffset() { }

	protected abstract float get_CellSize() { }

	private float get_MaxScrollPosition() { }

	private float get_PaddingHeadLength() { }

	protected override bool get_Scrollable() { }

	protected Scroller get_Scroller() { }

	private float get_ScrollLength() { }

	private float get_ViewportLength() { }

	protected virtual void Initialize() { }

	protected override void JumpTo(int itemIndex, float alignment = 0,5) { }

	private void OnScrollerValueChanged(float p) { }

	protected override void OnValidate() { }

	protected virtual void Refresh() { }

	protected void RefreshScroller() { }

	protected virtual void Relayout() { }

	protected override void ScrollTo(int index, float duration, float alignment = 0,5, Action onComplete = null) { }

	protected override void ScrollTo(int index, float duration, Ease easing, float alignment = 0,5, Action onComplete = null) { }

	private void ShrinkScrollbar(float offset) { }

	protected float ToFancyScrollViewPosition(float position) { }

	protected float ToScrollerPosition(float position) { }

	protected float ToScrollerPosition(float position, float alignment = 0,5) { }

	protected virtual void UpdateContents(IList<TItemData> items) { }

	protected void UpdatePosition(float position) { }

	protected void UpdateScrollbarSize(float viewportLength) { }

}

