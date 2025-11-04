namespace Doozy.Runtime.UIManager.Triggers;

[DisallowMultipleComponent]
public class UITooltipTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	[CompilerGenerated]
	private sealed class <ShowDelayCoroutine>d__51 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UITooltipTrigger <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <ShowDelayCoroutine>d__51(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private static readonly HashSet<UITooltipTrigger> <database>k__BackingField; //Field offset: 0x0
	public string UITooltipName; //Field offset: 0x20
	public bool ShowOnPointerEnter; //Field offset: 0x28
	public bool HideOnPointerExit; //Field offset: 0x29
	public bool ShowOnPointerClick; //Field offset: 0x2A
	public bool HideOnPointerClick; //Field offset: 0x2B
	public bool OverrideParentMode; //Field offset: 0x2C
	public Parenting ParentMode; //Field offset: 0x30
	public bool OverrideTrackingMode; //Field offset: 0x34
	public Tracking TrackingMode; //Field offset: 0x38
	public bool OverridePositionMode; //Field offset: 0x3C
	public Positioning PositionMode; //Field offset: 0x40
	public UITagId ParentTag; //Field offset: 0x48
	public UITagId FollowTag; //Field offset: 0x50
	public bool OverridePositionOffset; //Field offset: 0x58
	public Vector3 PositionOffset; //Field offset: 0x5C
	public bool OverrideMaximumWidth; //Field offset: 0x68
	public float MaximumWidth; //Field offset: 0x6C
	[SerializeField]
	private float ShowDelay; //Field offset: 0x70
	public List<String> Texts; //Field offset: 0x78
	public List<Sprite> Sprites; //Field offset: 0x80
	public List<UnityEvent> Events; //Field offset: 0x88
	public ModyEvent OnShowCallback; //Field offset: 0x90
	public ModyEvent OnHideCallback; //Field offset: 0x98
	[CompilerGenerated]
	private UITooltip <tooltip>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <isValid>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private Coroutine <showDelayCoroutine>k__BackingField; //Field offset: 0xB0

	[ClearOnReload]
	public static HashSet<UITooltipTrigger> database
	{
		[CompilerGenerated]
		 get { } //Length: 83
	}

	private bool isValid
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool isWaitingToShow
	{
		 get { } //Length: 12
	}

	public float showDelay
	{
		 get { } //Length: 6
		 set { } //Length: 15
	}

	private Coroutine showDelayCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private UITooltip tooltip
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private static UITooltipTrigger() { }

	public UITooltipTrigger() { }

	[CompilerGenerated]
	private void <HideTooltip>b__54_0() { }

	private void Awake() { }

	[CompilerGenerated]
	public static HashSet<UITooltipTrigger> get_database() { }

	[CompilerGenerated]
	private bool get_isValid() { }

	public bool get_isWaitingToShow() { }

	public float get_showDelay() { }

	[CompilerGenerated]
	private Coroutine get_showDelayCoroutine() { }

	[CompilerGenerated]
	public UITooltip get_tooltip() { }

	public override void HideTooltip() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	[CompilerGenerated]
	private void set_isValid(bool value) { }

	public void set_showDelay(float value) { }

	[CompilerGenerated]
	private void set_showDelayCoroutine(Coroutine value) { }

	[CompilerGenerated]
	private void set_tooltip(UITooltip value) { }

	[IteratorStateMachine(typeof(<ShowDelayCoroutine>d__51))]
	private IEnumerator ShowDelayCoroutine() { }

	public override void ShowTooltip() { }

	private void StopShowDelayCoroutine() { }

	private void Validate() { }

}

