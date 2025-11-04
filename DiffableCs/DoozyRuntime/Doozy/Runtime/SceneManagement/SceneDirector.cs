namespace Doozy.Runtime.SceneManagement;

[AddComponentMenu("Scene Management/Scene Director")]
public class SceneDirector : SingletonBehaviour<SceneDirector>
{
	public const string k_StreamCategory = "SceneManagement"; //Field offset: 0x0
	public const string k_StreamName = "SceneDirector"; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x0
	public bool DebugMode; //Field offset: 0x20
	[SerializeField]
	private ActiveSceneChangedEvent OnActiveSceneChanged; //Field offset: 0x28
	[SerializeField]
	private SceneLoadedEvent OnSceneLoaded; //Field offset: 0x30
	[SerializeField]
	private SceneUnloadedEvent OnSceneUnloaded; //Field offset: 0x38
	[CompilerGenerated]
	private SignalReceiver <receiver>k__BackingField; //Field offset: 0x40

	public bool debug
	{
		 get { } //Length: 77
	}

	public ActiveSceneChangedEvent onActiveSceneChanged
	{
		 get { } //Length: 300
	}

	public SceneLoadedEvent onSceneLoaded
	{
		 get { } //Length: 300
	}

	public SceneUnloadedEvent onSceneUnloaded
	{
		 get { } //Length: 300
	}

	private SignalReceiver receiver
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public static SceneManagementSettings settings
	{
		 get { } //Length: 53
	}

	public static SignalStream stream
	{
		 get { } //Length: 265
	}

	public SceneDirector() { }

	private void ActiveSceneChanged(Scene current, Scene next) { }

	public static SceneDirector AddToScene(bool selectGameObjectAfterCreation = false) { }

	protected virtual void Awake() { }

	public bool get_debug() { }

	public ActiveSceneChangedEvent get_onActiveSceneChanged() { }

	public SceneLoadedEvent get_onSceneLoaded() { }

	public SceneUnloadedEvent get_onSceneUnloaded() { }

	[CompilerGenerated]
	private SignalReceiver get_receiver() { }

	public static SceneManagementSettings get_settings() { }

	public static SignalStream get_stream() { }

	public static SceneLoader LoadSceneAsync(int sceneBuildIndex, LoadSceneMode loadSceneMode) { }

	public static SceneLoader LoadSceneAsync(string sceneName, LoadSceneMode loadSceneMode) { }

	public static SceneLoader LoadSceneAsync(Scene scene, LoadSceneMode loadSceneMode) { }

	private static void Log(string message, object context) { }

	private void Log(string message) { }

	protected virtual void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void ProcessSignal(Signal signal) { }

	private void SceneLoaded(Scene scene, LoadSceneMode mode) { }

	private void SceneUnloaded(Scene unloadedScene) { }

	[CompilerGenerated]
	private void set_receiver(SignalReceiver value) { }

	public static AsyncOperation UnloadSceneAsync(Scene scene) { }

	public static AsyncOperation UnloadSceneAsync(int sceneBuildIndex) { }

	public static AsyncOperation UnloadSceneAsync(string sceneName) { }

}

