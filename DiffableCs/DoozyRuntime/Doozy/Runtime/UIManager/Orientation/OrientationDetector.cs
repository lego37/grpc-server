namespace Doozy.Runtime.UIManager.Orientation;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Canvas))]
public class OrientationDetector : SingletonBehaviour<OrientationDetector>
{
	[CompilerGenerated]
	private sealed class <CheckOrientation>d__49 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OrientationDetector <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <wait>5__2; //Field offset: 0x28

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
		public <CheckOrientation>d__49(int <>1__state) { }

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
	private sealed class <Start>d__44 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OrientationDetector <>4__this; //Field offset: 0x20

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
		public <Start>d__44(int <>1__state) { }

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

	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x0
	private RectTransform m_RectTransform; //Field offset: 0x20
	private Canvas m_Canvas; //Field offset: 0x28
	public DetectedOrientationEvent OnOrientationChanged; //Field offset: 0x30
	public ModyEvent OnAnyOrientation; //Field offset: 0x38
	public ModyEvent OnPortraitOrientation; //Field offset: 0x40
	public ModyEvent OnLandscapeOrientation; //Field offset: 0x48
	[SerializeField]
	private DetectedOrientation CurrentOrientation; //Field offset: 0x50
	[CompilerGenerated]
	private ScreenOrientation <previousScreenOrientation>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private int <orientationCheckCount>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Coroutine <orientationCheckCoroutine>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private float <checkInterval>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private bool <firstOrientationCheck>k__BackingField; //Field offset: 0x6C

	public Canvas canvas
	{
		 get { } //Length: 340
	}

	private float checkInterval
	{
		[CompilerGenerated]
		private get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private DetectedOrientation currentOrientation
	{
		 get { } //Length: 4
		private set { } //Length: 4
	}

	private bool firstOrientationCheck
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private Coroutine orientationCheckCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private int orientationCheckCount
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private ScreenOrientation previousScreenOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public RectTransform rectTransform
	{
		 get { } //Length: 340
	}

	public static SignalStream stream
	{
		 get { } //Length: 329
	}

	private static string streamCategory
	{
		private get { } //Length: 49
	}

	private static string streamName
	{
		private get { } //Length: 49
	}

	public OrientationDetector() { }

	protected virtual void Awake() { }

	public void CheckDeviceOrientation(bool forceUpdate) { }

	public void CheckDeviceOrientation() { }

	[IteratorStateMachine(typeof(<CheckOrientation>d__49))]
	private IEnumerator CheckOrientation() { }

	public Canvas get_canvas() { }

	[CompilerGenerated]
	private float get_checkInterval() { }

	public DetectedOrientation get_currentOrientation() { }

	[CompilerGenerated]
	private bool get_firstOrientationCheck() { }

	[CompilerGenerated]
	private Coroutine get_orientationCheckCoroutine() { }

	[CompilerGenerated]
	private int get_orientationCheckCount() { }

	[CompilerGenerated]
	public ScreenOrientation get_previousScreenOrientation() { }

	public RectTransform get_rectTransform() { }

	public static SignalStream get_stream() { }

	private static string get_streamCategory() { }

	private static string get_streamName() { }

	public void Initialize() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnRectTransformDimensionsChange() { }

	private void Reset() { }

	[CompilerGenerated]
	private void set_checkInterval(float value) { }

	private void set_currentOrientation(DetectedOrientation value) { }

	[CompilerGenerated]
	private void set_firstOrientationCheck(bool value) { }

	[CompilerGenerated]
	private void set_orientationCheckCoroutine(Coroutine value) { }

	[CompilerGenerated]
	private void set_orientationCheckCount(int value) { }

	[CompilerGenerated]
	private void set_previousScreenOrientation(ScreenOrientation value) { }

	[IteratorStateMachine(typeof(<Start>d__44))]
	private IEnumerator Start() { }

	private void StartCheckOrientation() { }

	private void StopCheckOrientation() { }

	private void UpdateOrientation(DetectedOrientation orientation) { }

}

