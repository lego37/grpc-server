namespace Uncapped;

public class RGameInit : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<AsyncOperationHandle`1<LocalizationSettings>> <>9__20_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Start>b__20_0(AsyncOperationHandle<LocalizationSettings> _) { }

	}

	[CompilerGenerated]
	private sealed class <SmokeTestTimeout>d__27 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <SmokeTestTimeout>d__27(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <Start>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RGameInit <>4__this; //Field offset: 0x28
		private List<Task> <loadTableTasks>5__2; //Field offset: 0x30
		private List<Task> <loadAllUIPrefabs>5__3; //Field offset: 0x38
		private AsyncOperationHandle<GameSceneSO> <sceneSOHandle>5__4; //Field offset: 0x40
		private TaskAwaiter <>u__1; //Field offset: 0x60
		private TaskAwaiter<GameSceneSO> <>u__2; //Field offset: 0x68
		private TaskAwaiter<SceneInstance> <>u__3; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <TryToTransit>d__21 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public RGameInit <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <TryToTransit>d__21(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static StreamWriter SmokeTestLogWriter; //Field offset: 0x0
	private static string StopwatchStartContext; //Field offset: 0x8
	private static Stopwatch InitializationStopwatch; //Field offset: 0x10
	private static int LaunchesInDomain; //Field offset: 0x18
	private static GlobalUIInputHandler GlobalInputHandler; //Field offset: 0x20
	public RGameRequiredTables Tables; //Field offset: 0x20
	[SerializeField]
	private AssetReferenceT<GameSceneSO> _managersSceneSO; //Field offset: 0x28
	[SerializeField]
	private AssetReference _ftueScenePreloading; //Field offset: 0x30
	[SerializeField]
	private FlowController _introFlowController; //Field offset: 0x38
	[SerializeField]
	private LockAspectRatioBehaviour _initCameraAspectRatioLock; //Field offset: 0x40
	[SerializeField]
	private Camera _camera; //Field offset: 0x48
	[SerializeField]
	private AssetReference _introVideoCanvas; //Field offset: 0x50
	[SerializeField]
	private RectTransform _introVideoCanvasParent; //Field offset: 0x58
	private CoroutineHandle _smokeTestTimeout; //Field offset: 0x60
	private AsyncOperationHandle<SceneInstance> _managerSceneHandle; //Field offset: 0x68
	private bool _loadingFinish; //Field offset: 0x88
	private AsyncOperationHandle<GameObject> _introVideoHandle; //Field offset: 0x90
	private bool _isIntroLoaded; //Field offset: 0xB0
	private bool _triggerUIFinished; //Field offset: 0xB1

	private static RGameInit() { }

	public RGameInit() { }

	[CompilerGenerated]
	private void <SetupIntroCinematicOnCondition>b__30_0(AsyncOperationHandle<GameObject> obj) { }

	protected void Awake() { }

	private void OnCinematicFinished(VideoPlayer player) { }

	private void OnCinematicSkipped(CinematicController controller) { }

	protected void OnDestroy() { }

	private void ReleaseVideo() { }

	public void SetupIntroCinematicOnCondition() { }

	private static void SmokeTestErrorHandling(string logString, string stackTrace, LogType type) { }

	[IteratorStateMachine(typeof(<SmokeTestTimeout>d__27))]
	private IEnumerator<Single> SmokeTestTimeout() { }

	[AsyncStateMachine(typeof(<Start>d__20))]
	protected void Start() { }

	private static void StartInitializationRecording(string context) { }

	private static void StopAndStartInitializationRecording(string context, Nullable<Double> maxExpectedTimeFreshDomain = null, Nullable<Double> maxExpectedTimeReusedDomain = null) { }

	private static void StopInitializationRecording(string context, Nullable<Double> maxExpectedTimeFreshDomain = null, Nullable<Double> maxExpectedTimeReusedDomain = null) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void SubsystemRegistration() { }

	public void TriggerUIFinish() { }

	[IteratorStateMachine(typeof(<TryToTransit>d__21))]
	private IEnumerator<Single> TryToTransit() { }

}

