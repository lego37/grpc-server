namespace Doozy.Runtime.UIManager.Containers;

[AddComponentMenu("UI/Containers/UITooltip")]
[DisallowMultipleComponent]
public class UITooltip : UIContainerComponent<UITooltip>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UITooltip, Boolean> <>9__8_0; //Field offset: 0x8
		public static Func<TextMeshProUGUI, Single> <>9__149_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal float <ApplyMaximumWidth>b__149_0(TextMeshProUGUI label) { }

		internal bool <get_visibleTooltips>b__8_0(UITooltip item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass158_0
	{
		public UITooltip tooltip; //Field offset: 0x10

		public <>c__DisplayClass158_0() { }

		internal void <Get>b__0() { }

	}

	internal enum Parenting
	{
		TooltipsCanvas = 0,
		TooltipTrigger = 1,
		UITag = 2,
	}

	internal enum Positioning
	{
		TopLeft = 0,
		TopCenter = 1,
		TopRight = 2,
		MiddleLeft = 3,
		MiddleCenter = 4,
		MiddleRight = 5,
		BottomLeft = 6,
		BottomCenter = 7,
		BottomRight = 8,
	}

	internal enum Tracking
	{
		Disabled = 0,
		FollowPointer = 1,
		FollowTrigger = 2,
		FollowTarget = 3,
	}

	public const int k_MaxSortingOrder = 32767; //Field offset: 0x0
	public const string k_DefaultTooltipName = "None"; //Field offset: 0x0
	public const string k_DefaultTooltipCanvasUITagCategory = "UITooltip"; //Field offset: 0x0
	public const string k_DefaultTooltipCanvasUITagName = "Canvas"; //Field offset: 0x0
	[ClearOnReload]
	private static Canvas s_tooltipsCanvas; //Field offset: 0x0
	private static InputSystemUIInputModule s_inputSystemUIInputModule; //Field offset: 0x8
	private LayoutElement m_LayoutElement; //Field offset: 0x110
	private Canvas m_TooltipRootCanvas; //Field offset: 0x118
	[CompilerGenerated]
	private RectTransform <tooltipRootCanvasRectTransform>k__BackingField; //Field offset: 0x120
	private RectTransform m_TargetRectTransform; //Field offset: 0x128
	[CompilerGenerated]
	private Canvas <targetRootCanvas>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private RectTransform <targetRootCanvasRectTransform>k__BackingField; //Field offset: 0x138
	public List<TextMeshProUGUI> Labels; //Field offset: 0x140
	public List<Image> Images; //Field offset: 0x148
	public List<UIButton> Buttons; //Field offset: 0x150
	public Parenting ParentMode; //Field offset: 0x158
	public Tracking TrackingMode; //Field offset: 0x15C
	public Positioning PositionMode; //Field offset: 0x160
	public UITagId ParentTag; //Field offset: 0x168
	public UITagId FollowTag; //Field offset: 0x170
	public Vector3 PositionOffset; //Field offset: 0x178
	public float MaximumWidth; //Field offset: 0x184
	public bool KeepInScreen; //Field offset: 0x188
	public bool OverrideSorting; //Field offset: 0x189
	public bool HideOnAnyButton; //Field offset: 0x18A
	public bool HideOnBackButton; //Field offset: 0x18B
	[CompilerGenerated]
	private bool <showHasBeenCalled>k__BackingField; //Field offset: 0x18C
	[CompilerGenerated]
	private bool <hideHasBeenCalled>k__BackingField; //Field offset: 0x18D
	[CompilerGenerated]
	private bool <showHasMovement>k__BackingField; //Field offset: 0x18E
	[CompilerGenerated]
	private bool <hideHasMovement>k__BackingField; //Field offset: 0x18F
	[CompilerGenerated]
	private UIMoveReaction <showMoveReaction>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private UIMoveReaction <hideMoveReaction>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private bool <addedHideEventToButtons>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private bool <addedHideOnClick>k__BackingField; //Field offset: 0x1A1
	[CompilerGenerated]
	private RectTransform <parentRectTransform>k__BackingField; //Field offset: 0x1A8
	private UITooltipTrigger m_Trigger; //Field offset: 0x1B0
	[CompilerGenerated]
	private RectTransform <triggerRectTransform>k__BackingField; //Field offset: 0x1B8
	private GameObject m_FollowTarget; //Field offset: 0x1C0
	[CompilerGenerated]
	private RectTransform <followTargetRectTransform>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private SignalReceiver <backButtonReceiver>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private bool <updateTarget>k__BackingField; //Field offset: 0x1D8

	private bool addedHideEventToButtons
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool addedHideOnClick
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public SignalReceiver backButtonReceiver
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public GameObject followTarget
	{
		 get { } //Length: 8
		 set { } //Length: 542
	}

	public private RectTransform followTargetRectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool hasButtons
	{
		 get { } //Length: 101
	}

	public bool hasFollowTarget
	{
		 get { } //Length: 205
	}

	public bool hasFollowTargetRectTransform
	{
		 get { } //Length: 205
	}

	public bool hasImages
	{
		 get { } //Length: 101
	}

	public bool hasLabels
	{
		 get { } //Length: 101
	}

	public bool hasTrigger
	{
		 get { } //Length: 205
	}

	public bool hasTriggerRectTransform
	{
		 get { } //Length: 205
	}

	public float height
	{
		 get { } //Length: 115
	}

	private bool hideHasBeenCalled
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool hideHasMovement
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private UIMoveReaction hideMoveReaction
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public static InputSystemUIInputModule inputModule
	{
		 get { } //Length: 630
	}

	public LayoutElement layoutElement
	{
		 get { } //Length: 464
	}

	public internal RectTransform parentRectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public float pivotX
	{
		 get { } //Length: 116
	}

	public float pivotY
	{
		 get { } //Length: 116
	}

	public static Vector2 pointerPosition
	{
		 get { } //Length: 87
	}

	public Rect rect
	{
		 get { } //Length: 138
	}

	private bool showHasBeenCalled
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool showHasMovement
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private UIMoveReaction showMoveReaction
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal RectTransform targetRectTransform
	{
		internal get { } //Length: 8
		internal set { } //Length: 848
	}

	internal Canvas targetRootCanvas
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal RectTransform targetRootCanvasRectTransform
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal Canvas tooltipRootCanvas
	{
		internal get { } //Length: 8
		internal set { } //Length: 542
	}

	internal RectTransform tooltipRootCanvasRectTransform
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public static Canvas tooltipsCanvas
	{
		 get { } //Length: 1686
		 set { } //Length: 151
	}

	public UITooltipTrigger trigger
	{
		 get { } //Length: 8
		 set { } //Length: 542
	}

	public private RectTransform triggerRectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal bool updateTarget
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public static IEnumerable<UITooltip> visibleTooltips
	{
		 get { } //Length: 429
	}

	public float width
	{
		 get { } //Length: 115
	}

	public UITooltip() { }

	[CompilerGenerated]
	private void <Awake>b__135_0(Signal signal) { }

	[CompilerGenerated]
	private bool <CheckIfShowOrHideHaveMoveReactions>b__145_0(Reaction r) { }

	[CompilerGenerated]
	private bool <CheckIfShowOrHideHaveMoveReactions>b__145_1(Reaction r) { }

	[CompilerGenerated]
	private bool <CheckIfShowOrHideHaveMoveReactions>b__145_2(Reaction r) { }

	[CompilerGenerated]
	private bool <CheckIfShowOrHideHaveMoveReactions>b__145_3(Reaction r) { }

	[CompilerGenerated]
	private void <Show>b__140_0() { }

	private void ApplyHideOnAnyButton() { }

	private void ApplyKeepInScreen() { }

	private void ApplyMaximumWidth() { }

	private void ApplyPositioning() { }

	private void ApplyTracking() { }

	protected virtual void Awake() { }

	private Vector3 CalculatePositioningWhenTrackingIsDisabled() { }

	private Vector3 CalculatePositioningWhenTrackingIsEnabled() { }

	private Vector3 CalculatePositioningWhenTrackingIsFollowPointer() { }

	private void CheckIfShowOrHideHaveMoveReactions() { }

	public static UITooltip Get(string tooltipName) { }

	[CompilerGenerated]
	private bool get_addedHideEventToButtons() { }

	[CompilerGenerated]
	private bool get_addedHideOnClick() { }

	[CompilerGenerated]
	public SignalReceiver get_backButtonReceiver() { }

	public GameObject get_followTarget() { }

	[CompilerGenerated]
	public RectTransform get_followTargetRectTransform() { }

	public bool get_hasButtons() { }

	public bool get_hasFollowTarget() { }

	public bool get_hasFollowTargetRectTransform() { }

	public bool get_hasImages() { }

	public bool get_hasLabels() { }

	public bool get_hasTrigger() { }

	public bool get_hasTriggerRectTransform() { }

	public float get_height() { }

	[CompilerGenerated]
	private bool get_hideHasBeenCalled() { }

	[CompilerGenerated]
	private bool get_hideHasMovement() { }

	[CompilerGenerated]
	private UIMoveReaction get_hideMoveReaction() { }

	public static InputSystemUIInputModule get_inputModule() { }

	public LayoutElement get_layoutElement() { }

	[CompilerGenerated]
	public RectTransform get_parentRectTransform() { }

	public float get_pivotX() { }

	public float get_pivotY() { }

	public static Vector2 get_pointerPosition() { }

	public Rect get_rect() { }

	[CompilerGenerated]
	private bool get_showHasBeenCalled() { }

	[CompilerGenerated]
	private bool get_showHasMovement() { }

	[CompilerGenerated]
	private UIMoveReaction get_showMoveReaction() { }

	internal RectTransform get_targetRectTransform() { }

	[CompilerGenerated]
	internal Canvas get_targetRootCanvas() { }

	[CompilerGenerated]
	internal RectTransform get_targetRootCanvasRectTransform() { }

	internal Canvas get_tooltipRootCanvas() { }

	[CompilerGenerated]
	internal RectTransform get_tooltipRootCanvasRectTransform() { }

	public static Canvas get_tooltipsCanvas() { }

	public UITooltipTrigger get_trigger() { }

	[CompilerGenerated]
	public RectTransform get_triggerRectTransform() { }

	[CompilerGenerated]
	internal bool get_updateTarget() { }

	public static IEnumerable<UITooltip> get_visibleTooltips() { }

	public float get_width() { }

	public RectTransform GetParent() { }

	private static Vector3 GetPositionOffset(RectTransform rectTransform, Positioning positionMode) { }

	public void HideAllTooltips() { }

	public virtual void InstantShow(bool triggerCallbacks) { }

	private void LateUpdate() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	private void set_addedHideEventToButtons(bool value) { }

	[CompilerGenerated]
	private void set_addedHideOnClick(bool value) { }

	[CompilerGenerated]
	public void set_backButtonReceiver(SignalReceiver value) { }

	public void set_followTarget(GameObject value) { }

	[CompilerGenerated]
	private void set_followTargetRectTransform(RectTransform value) { }

	[CompilerGenerated]
	private void set_hideHasBeenCalled(bool value) { }

	[CompilerGenerated]
	private void set_hideHasMovement(bool value) { }

	[CompilerGenerated]
	private void set_hideMoveReaction(UIMoveReaction value) { }

	[CompilerGenerated]
	internal void set_parentRectTransform(RectTransform value) { }

	[CompilerGenerated]
	private void set_showHasBeenCalled(bool value) { }

	[CompilerGenerated]
	private void set_showHasMovement(bool value) { }

	[CompilerGenerated]
	private void set_showMoveReaction(UIMoveReaction value) { }

	internal void set_targetRectTransform(RectTransform value) { }

	[CompilerGenerated]
	private void set_targetRootCanvas(Canvas value) { }

	[CompilerGenerated]
	private void set_targetRootCanvasRectTransform(RectTransform value) { }

	internal void set_tooltipRootCanvas(Canvas value) { }

	[CompilerGenerated]
	private void set_tooltipRootCanvasRectTransform(RectTransform value) { }

	public static void set_tooltipsCanvas(Canvas value) { }

	public void set_trigger(UITooltipTrigger value) { }

	[CompilerGenerated]
	private void set_triggerRectTransform(RectTransform value) { }

	[CompilerGenerated]
	internal void set_updateTarget(bool value) { }

	public virtual void Show() { }

	public static void ShowAllTooltips() { }

	public void UpdateTarget() { }

	public override void Validate() { }

}

