namespace Doozy.Runtime.UIManager.Containers;

[AddComponentMenu("UI/Containers/UIView")]
[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(GraphicRaycaster))]
public class UIView : UIContainerComponent<UIView>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIView, Boolean> <>9__4_0; //Field offset: 0x8
		public static Func<UIView, Boolean> <>9__6_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <get_hiddenViews>b__6_0(UIView view) { }

		internal bool <get_visibleViews>b__4_0(UIView view) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public UIView <>4__this; //Field offset: 0x10
		public ShowHideExecute execute; //Field offset: 0x18

		public <>c__DisplayClass26_0() { }

		internal void <Execute>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public UIView <>4__this; //Field offset: 0x10
		public ContainerBehaviour behaviour; //Field offset: 0x18

		public <>c__DisplayClass30_0() { }

		internal void <RunBehaviour>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public string category; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass31_0() { }

		internal bool <GetViews>b__0(UIView view) { }

		internal bool <GetViews>b__1(UIView view) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public string category; //Field offset: 0x10

		public <>c__DisplayClass32_0() { }

		internal bool <GetAllViewsInCategory>b__0(UIView view) { }

	}

	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x0
	[CompilerGenerated]
	private SignalReceiver <receiver>k__BackingField; //Field offset: 0x110
	public UIViewId Id; //Field offset: 0x118
	[SerializeField]
	private TargetOrientation TargetOrientation; //Field offset: 0x120

	private bool canShow
	{
		private get { } //Length: 369
	}

	private static DetectedOrientation currentDeviceOrientation
	{
		private get { } //Length: 67
	}

	public static IEnumerable<UIView> hiddenViews
	{
		 get { } //Length: 429
	}

	private SignalReceiver receiver
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public static SignalStream stream
	{
		 get { } //Length: 265
	}

	public TargetOrientation targetOrientation
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	private static bool useOrientationDetection
	{
		private get { } //Length: 68
	}

	public static IEnumerable<UIView> visibleViews
	{
		 get { } //Length: 429
	}

	public UIView() { }

	[CompilerGenerated]
	private void <OnOrientationChanged>b__29_0() { }

	[CompilerGenerated]
	private void <OnOrientationChanged>b__29_1() { }

	protected virtual void Awake() { }

	private void ConnectToOrientationDetector() { }

	private void DisconnectFromOrientationDetector() { }

	private void Execute(ShowHideExecute execute) { }

	private bool get_canShow() { }

	private static DetectedOrientation get_currentDeviceOrientation() { }

	public static IEnumerable<UIView> get_hiddenViews() { }

	[CompilerGenerated]
	private SignalReceiver get_receiver() { }

	public static SignalStream get_stream() { }

	public TargetOrientation get_targetOrientation() { }

	private static bool get_useOrientationDetection() { }

	public static IEnumerable<UIView> get_visibleViews() { }

	public static IEnumerable<UIView> GetAllViewsInCategory(string category) { }

	public static IEnumerable<UIView> GetViews(Game id) { }

	public static IEnumerable<UIView> GetViews(string category, string name) { }

	public static IEnumerable<UIView> GetViews(UI id) { }

	public static void Hide(Game id, bool instant = false) { }

	public static void Hide(string category, string name, bool instant = false) { }

	public static void Hide(UI id, bool instant = false) { }

	public static void Hide(string category, string name, bool instant, int playerIndex) { }

	public static void HideAllViews(bool instant = false) { }

	public static void HideAllViews(bool instant, int playerIndex) { }

	public static void HideCategory(string category, bool instant = false) { }

	public static void HideCategory(string category, bool instant, int playerIndex) { }

	protected virtual void OnDestroy() { }

	private void OnOrientationChanged(DetectedOrientation orientation) { }

	private void ProcessSignal(Signal signal) { }

	protected virtual void RunBehaviour(ContainerBehaviour behaviour) { }

	[CompilerGenerated]
	private void set_receiver(SignalReceiver value) { }

	public void set_targetOrientation(TargetOrientation value) { }

	public static void Show(string category, string name, bool instant = false) { }

	public static void Show(string category, string name, bool instant, int playerIndex) { }

	public static void Show(Game id, bool instant = false) { }

	public static void Show(UI id, bool instant = false) { }

	public static void ShowCategory(string category, bool instant, int playerIndex) { }

	public static void ShowCategory(string category, bool instant = false) { }

	internal static void Toggle(string category, string name, ShowHideExecute execute, int playerIndex) { }

}

