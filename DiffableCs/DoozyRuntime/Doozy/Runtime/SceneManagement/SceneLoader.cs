namespace Doozy.Runtime.SceneManagement;

[AddComponentMenu("Scene Management/Scene Loader")]
public class SceneLoader : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Progressor> <>9__87_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <ResetProgress>b__87_0(Progressor p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		public float value; //Field offset: 0x10

		public <>c__DisplayClass45_0() { }

		internal void <set_progress>b__0(Progressor p) { }

	}

	[CompilerGenerated]
	private sealed class <AsynchronousLoad>d__89 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SceneLoader <>4__this; //Field offset: 0x20
		public string sceneName; //Field offset: 0x28
		public LoadSceneMode mode; //Field offset: 0x30
		private bool <sceneLoadedAndReady>5__2; //Field offset: 0x34
		private bool <activatingScene>5__3; //Field offset: 0x35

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
		public <AsynchronousLoad>d__89(int <>1__state) { }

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
	private sealed class <AsynchronousLoad>d__90 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SceneLoader <>4__this; //Field offset: 0x20
		public int sceneBuildIndex; //Field offset: 0x28
		public LoadSceneMode mode; //Field offset: 0x2C
		private bool <sceneLoadedAndReady>5__2; //Field offset: 0x30
		private bool <activatingScene>5__3; //Field offset: 0x31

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
		public <AsynchronousLoad>d__90(int <>1__state) { }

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
	private sealed class <SelfDestruct>d__91 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SceneLoader <>4__this; //Field offset: 0x20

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
		public <SelfDestruct>d__91(int <>1__state) { }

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

	internal enum State
	{
		Idle = 0,
		LoadScene = 1,
		Loading = 2,
		SceneLoaded = 3,
		ActivatingScene = 4,
	}

	public const string k_StreamCategory = "SceneManagement"; //Field offset: 0x0
	public const string k_StreamName = "SceneLoader"; //Field offset: 0x0
	public const GetSceneBy k_DefaultGetSceneBy = 0; //Field offset: 0x0
	public const LoadSceneMode k_DefaultLoadSceneMode = 0; //Field offset: 0x0
	public const bool k_DefaultAutoSceneActivation = True; //Field offset: 0x0
	public const bool k_DefaultPreventLoadingSameScene = False; //Field offset: 0x0
	public const bool k_DefaultSelfDestructAfterSceneLoaded = False; //Field offset: 0x0
	public const float k_DefaultSceneActivationDelay = 0,2; //Field offset: 0x0
	public const int k_DefaultBuildIndex = 0; //Field offset: 0x0
	public const string k_DefaultSceneName = ""; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly HashSet<SceneLoader> <database>k__BackingField; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x8
	public bool DebugMode; //Field offset: 0x20
	public ModyEvent OnLoadScene; //Field offset: 0x28
	public ModyEvent OnSceneLoaded; //Field offset: 0x30
	public ModyEvent OnSceneActivated; //Field offset: 0x38
	public FloatEvent OnProgressChanged; //Field offset: 0x40
	[CompilerGenerated]
	private AsyncOperation <currentAsyncOperation>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private bool AllowSceneActivation; //Field offset: 0x50
	[SerializeField]
	private bool PreventLoadingSameScene; //Field offset: 0x51
	public GetSceneBy GetSceneBy; //Field offset: 0x54
	public LoadSceneMode LoadSceneMode; //Field offset: 0x58
	[SerializeField]
	private List<Progressor> Progressors; //Field offset: 0x60
	public float SceneActivationDelay; //Field offset: 0x68
	public int SceneBuildIndex; //Field offset: 0x6C
	public string SceneName; //Field offset: 0x70
	public bool SelfDestructAfterSceneLoaded; //Field offset: 0x78
	private State m_CurrentState; //Field offset: 0x7C
	private bool m_LoadInProgress; //Field offset: 0x80
	private bool m_SceneLoadedAndReady; //Field offset: 0x81
	private bool m_ActivatingScene; //Field offset: 0x82
	private float m_SceneLoadedAndReadyTime; //Field offset: 0x84
	private float m_Progress; //Field offset: 0x88

	public bool allowSceneActivation
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public private AsyncOperation currentAsyncOperation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private State currentState
	{
		 get { } //Length: 4
		private set { } //Length: 660
	}

	[ClearOnReload]
	public static HashSet<SceneLoader> database
	{
		[CompilerGenerated]
		 get { } //Length: 83
	}

	public bool debug
	{
		 get { } //Length: 134
	}

	public bool preventLoadingSameScene
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public private float progress
	{
		 get { } //Length: 9
		private set { } //Length: 397
	}

	public List<Progressor> progressors
	{
		 get { } //Length: 191
	}

	public static SceneManagementSettings settings
	{
		 get { } //Length: 53
	}

	public static SignalStream stream
	{
		 get { } //Length: 334
	}

	private static SceneLoader() { }

	public SceneLoader() { }

	public SceneLoader ActivateLoadedScene() { }

	public static void ActivateLoadedScenes() { }

	public SceneLoader AddProgressor(Progressor progressor) { }

	[IteratorStateMachine(typeof(<AsynchronousLoad>d__90))]
	private IEnumerator AsynchronousLoad(int sceneBuildIndex, LoadSceneMode mode) { }

	[IteratorStateMachine(typeof(<AsynchronousLoad>d__89))]
	private IEnumerator AsynchronousLoad(string sceneName, LoadSceneMode mode) { }

	private void Awake() { }

	public SceneLoader ClearProgressors() { }

	public bool get_allowSceneActivation() { }

	[CompilerGenerated]
	public AsyncOperation get_currentAsyncOperation() { }

	public State get_currentState() { }

	[CompilerGenerated]
	public static HashSet<SceneLoader> get_database() { }

	public bool get_debug() { }

	public bool get_preventLoadingSameScene() { }

	public float get_progress() { }

	public List<Progressor> get_progressors() { }

	public static SceneManagementSettings get_settings() { }

	public static SignalStream get_stream() { }

	public static SceneLoader GetLoader(Transform parent = null) { }

	public static bool IsSceneLoaded(string sceneName) { }

	public static bool IsSceneLoaded(int sceneBuildIndex) { }

	public SceneLoader LoadScene() { }

	public SceneLoader LoadSceneAsync(string sceneName, LoadSceneMode mode) { }

	public SceneLoader LoadSceneAsync(Scene scene, LoadSceneMode mode) { }

	public SceneLoader LoadSceneAsync() { }

	public SceneLoader LoadSceneAsync(int sceneBuildIndex, LoadSceneMode mode) { }

	public SceneLoader LoadSceneAsyncAdditive(int sceneBuildIndex) { }

	public SceneLoader LoadSceneAsyncAdditive(string sceneName) { }

	public SceneLoader LoadSceneAsyncAdditive(Scene scene) { }

	public SceneLoader LoadSceneAsyncSingle(int sceneBuildIndex) { }

	public SceneLoader LoadSceneAsyncSingle(string sceneName) { }

	public SceneLoader LoadSceneAsyncSingle(Scene scene) { }

	private void Log(string message) { }

	private static void Log(string message, object context) { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public SceneLoader RemoveProgressor(Progressor progressor) { }

	private void ResetProgress() { }

	[IteratorStateMachine(typeof(<SelfDestruct>d__91))]
	private IEnumerator SelfDestruct() { }

	public void set_allowSceneActivation(bool value) { }

	[CompilerGenerated]
	private void set_currentAsyncOperation(AsyncOperation value) { }

	private void set_currentState(State value) { }

	public void set_preventLoadingSameScene(bool value) { }

	private void set_progress(float value) { }

	public SceneLoader SetAllowSceneActivation(bool whenReadyAllowSceneActivation) { }

	public SceneLoader SetLoadSceneBy(GetSceneBy getSceneBy) { }

	public SceneLoader SetLoadSceneMode(LoadSceneMode loadSceneMode) { }

	public SceneLoader SetSceneActivationDelay(float sceneActivationDelay) { }

	public SceneLoader SetSceneBuildIndex(int sceneBuildIndex) { }

	public SceneLoader SetSceneName(string sceneName) { }

	public SceneLoader SetSelfDestructAfterSceneLoaded(bool selfDestruct) { }

	private void StartSceneLoad() { }

	private void Update() { }

}

