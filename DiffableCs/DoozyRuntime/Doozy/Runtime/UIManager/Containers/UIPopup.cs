namespace Doozy.Runtime.UIManager.Containers;

[AddComponentMenu("UI/Containers/UIPopup")]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(GraphicRaycaster))]
public class UIPopup : UIContainerComponent<UIPopup>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIPopup, Boolean> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <get_visiblePopups>b__7_0(UIPopup item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public UIPopup popup; //Field offset: 0x10
		public string queueName; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		internal void <ShowNextPopupInQueue>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass96_0
	{
		public UIPopup popup; //Field offset: 0x10

		public <>c__DisplayClass96_0() { }

		internal void <Get>b__0() { }

	}

	internal enum Parenting
	{
		PopupsCanvas = 0,
		UITag = 1,
	}

	public const int k_MaxSortingOrder = 32766; //Field offset: 0x0
	public const string k_DefaultPopupName = "None"; //Field offset: 0x0
	public const string k_DefaultPopupCanvasUITagCategory = "UIPopup"; //Field offset: 0x0
	public const string k_DefaultPopupCanvasUITagName = "Canvas"; //Field offset: 0x0
	public const string k_DefaultQueueName = "Default"; //Field offset: 0x0
	[ClearOnReload]
	private static Canvas s_popupsCanvas; //Field offset: 0x0
	[ClearOnReload]
	private static Dictionary<String, List`1<UIPopup>> s_queues; //Field offset: 0x8
	public Parenting ParentMode; //Field offset: 0x110
	public UITagId ParentTag; //Field offset: 0x118
	public bool OverrideSorting; //Field offset: 0x120
	public bool BlockBackButton; //Field offset: 0x121
	public bool RestoreSelectedAfterHide; //Field offset: 0x122
	public bool HideOnAnyButton; //Field offset: 0x123
	public bool HideOnBackButton; //Field offset: 0x124
	public bool HideOnClickContainer; //Field offset: 0x125
	public bool HideOnClickOverlay; //Field offset: 0x126
	public RectTransform Overlay; //Field offset: 0x128
	public RectTransform Container; //Field offset: 0x130
	public List<TextMeshProUGUI> Labels; //Field offset: 0x138
	public List<Image> Images; //Field offset: 0x140
	public List<UIButton> Buttons; //Field offset: 0x148
	[CompilerGenerated]
	private RectTransform <parentRectTransform>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private SignalReceiver <backButtonReceiver>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private bool <unblockBackButton>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private bool <addedHideOnClickOverlay>k__BackingField; //Field offset: 0x161
	[CompilerGenerated]
	private bool <addedHideOnClickContainer>k__BackingField; //Field offset: 0x162
	[CompilerGenerated]
	private bool <addedHideEventToButtons>k__BackingField; //Field offset: 0x163
	[CompilerGenerated]
	private GameObject <previouslySelectedGameObject>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private Coroutine <sortingCoroutine>k__BackingField; //Field offset: 0x170

	private bool addedHideEventToButtons
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool addedHideOnClickContainer
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool addedHideOnClickOverlay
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

	public bool hasButtons
	{
		 get { } //Length: 101
	}

	public bool hasContainer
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

	public bool hasOverlay
	{
		 get { } //Length: 205
	}

	public internal RectTransform parentRectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public static Canvas popupsCanvas
	{
		 get { } //Length: 1686
		 set { } //Length: 151
	}

	private GameObject previouslySelectedGameObject
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public static Dictionary<String, List`1<UIPopup>> queues
	{
		 get { } //Length: 254
	}

	private Coroutine sortingCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private bool unblockBackButton
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public static IEnumerable<UIPopup> visiblePopups
	{
		 get { } //Length: 429
	}

	public UIPopup() { }

	[CompilerGenerated]
	private void <AddOnClickToContainer>b__92_0(PointerEventData evt) { }

	[CompilerGenerated]
	private void <AddOnClickToOverlay>b__91_0(PointerEventData evt) { }

	[CompilerGenerated]
	private void <Awake>b__78_0(Signal signal) { }

	[CompilerGenerated]
	private void <StartSortingCoroutine>b__87_0() { }

	private void AddOnClickToContainer() { }

	private void AddOnClickToOverlay() { }

	public static void AddPopupToQueue(UIPopup popup, string queueName = "Default") { }

	private void ApplyHideOnAnyButton() { }

	protected virtual void Awake() { }

	public static void ClearQueue(string queueName = "Default") { }

	private void DisableBackButton() { }

	private void EnableBackButton() { }

	public static UIPopup Get(string popupName) { }

	[CompilerGenerated]
	private bool get_addedHideEventToButtons() { }

	[CompilerGenerated]
	private bool get_addedHideOnClickContainer() { }

	[CompilerGenerated]
	private bool get_addedHideOnClickOverlay() { }

	[CompilerGenerated]
	public SignalReceiver get_backButtonReceiver() { }

	public bool get_hasButtons() { }

	public bool get_hasContainer() { }

	public bool get_hasImages() { }

	public bool get_hasLabels() { }

	public bool get_hasOverlay() { }

	[CompilerGenerated]
	public RectTransform get_parentRectTransform() { }

	public static Canvas get_popupsCanvas() { }

	[CompilerGenerated]
	private GameObject get_previouslySelectedGameObject() { }

	public static Dictionary<String, List`1<UIPopup>> get_queues() { }

	[CompilerGenerated]
	private Coroutine get_sortingCoroutine() { }

	[CompilerGenerated]
	private bool get_unblockBackButton() { }

	public static IEnumerable<UIPopup> get_visiblePopups() { }

	public static UIPopup GetFirstPopupInQueue(string queueName = "Default") { }

	public RectTransform GetParent() { }

	public static List<UIPopup> GetQueue(string queueName = "Default") { }

	public virtual void Hide() { }

	public virtual void InstantHide() { }

	public virtual void InstantShow() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public static void RemovePopupFromQueue(UIPopup popup, string queueName = "Default") { }

	private void RestorePreviouslySelectedGameObject() { }

	private void SavePreviouslySelectedGameObject() { }

	[CompilerGenerated]
	private void set_addedHideEventToButtons(bool value) { }

	[CompilerGenerated]
	private void set_addedHideOnClickContainer(bool value) { }

	[CompilerGenerated]
	private void set_addedHideOnClickOverlay(bool value) { }

	[CompilerGenerated]
	public void set_backButtonReceiver(SignalReceiver value) { }

	[CompilerGenerated]
	internal void set_parentRectTransform(RectTransform value) { }

	public static void set_popupsCanvas(Canvas value) { }

	[CompilerGenerated]
	private void set_previouslySelectedGameObject(GameObject value) { }

	[CompilerGenerated]
	private void set_sortingCoroutine(Coroutine value) { }

	[CompilerGenerated]
	private void set_unblockBackButton(bool value) { }

	public virtual void Show() { }

	public static UIPopup ShowNextPopupInQueue(string queueName = "Default") { }

	private void StartSortingCoroutine() { }

	private void StopSortingCoroutine() { }

	public override void Validate() { }

}

