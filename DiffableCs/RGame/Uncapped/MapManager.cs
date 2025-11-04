namespace Uncapped;

public class MapManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public double loadingStartTime; //Field offset: 0x10
		public float minimumLoadingTime; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal bool <LoadCoroutine>b__0() { }

		internal bool <LoadCoroutine>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <InitMap>d__19 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public MapManager <>4__this; //Field offset: 0x18
		public SceneInstance mapScene; //Field offset: 0x20
		private PooledObject<List`1<GameObject>> <pooledObject>5__2; //Field offset: 0x30
		private Enumerator<GameObject> <>7__wrap2; //Field offset: 0x40
		private Map <map>5__4; //Field offset: 0x58
		private AsyncOperationHandle<MapMeta> <handle>5__5; //Field offset: 0x60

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
		public <InitMap>d__19(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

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
	private sealed class <LoadCoroutine>d__18 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public MapManager <>4__this; //Field offset: 0x18
		public AssetReference mapAddress; //Field offset: 0x20
		private <>c__DisplayClass18_0 <>8__1; //Field offset: 0x28
		public Action complete; //Field offset: 0x30
		private AsyncOperationHandle <unloadAsyncTask>5__2; //Field offset: 0x38
		private AsyncOperation <activationOp>5__3; //Field offset: 0x50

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
		public <LoadCoroutine>d__18(int <>1__state) { }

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

	private AsyncOperationHandle<SceneInstance> _loadingHandle; //Field offset: 0x20
	private Scene _loadedScene; //Field offset: 0x40
	private IGameDependenciesProvider _deps; //Field offset: 0x48
	public Action<AssetReference> OnLoadMapStarted; //Field offset: 0x50
	private List<ValueTuple`2<GameObject, Boolean>> _loadedSceneRootGameObjects; //Field offset: 0x58
	[CompilerGenerated]
	private Map <CurrentMap>k__BackingField; //Field offset: 0x60
	private AssetReference _lastLoadedMapAsset; //Field offset: 0x68
	private bool _existingLoadRunning; //Field offset: 0x70
	[SerializeField]
	private float _minimumLoadingScreenTime; //Field offset: 0x74
	[SerializeField]
	private float _minimumProvingGroundLoadingTime; //Field offset: 0x78

	public private Map CurrentMap
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool IsLoading
	{
		 get { } //Length: 150
	}

	public MapManager() { }

	[CompilerGenerated]
	public Map get_CurrentMap() { }

	public bool get_IsLoading() { }

	public void Init(IGameDependenciesProvider deps) { }

	[IteratorStateMachine(typeof(<InitMap>d__19))]
	private IEnumerator<Single> InitMap(SceneInstance mapScene) { }

	public bool IsTrackingLoadedMap(AssetReference sceneAddress) { }

	public void Load(AssetReference mapAddress, Action complete) { }

	[IteratorStateMachine(typeof(<LoadCoroutine>d__18))]
	private IEnumerator<Single> LoadCoroutine(AssetReference mapAddress, Action complete) { }

	[CompilerGenerated]
	private void set_CurrentMap(Map value) { }

	private void Simulation_SimulationShutdown(object sender, SimulationShutdownEventArgs e) { }

}

