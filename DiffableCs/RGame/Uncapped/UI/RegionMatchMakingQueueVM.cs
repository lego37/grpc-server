namespace Uncapped.UI;

public class RegionMatchMakingQueueVM : ViewModel, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <UpdateQueueSizes>d__11 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public RegionMatchMakingQueueVM <>4__this; //Field offset: 0x18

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
		public <UpdateQueueSizes>d__11(int <>1__state) { }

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

	[SerializeField]
	private GameMode _gameMode; //Field offset: 0x50
	private ServiceManager _serviceManager; //Field offset: 0x58
	private IGameSettingController _gameSettingController; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private CoroutineHandle _updateQueueHandle; //Field offset: 0x70
	private string _sceneName; //Field offset: 0x78
	private GameMode _currentGameMode; //Field offset: 0x80
	private int _queueSize; //Field offset: 0x84
	[HideInInspector]
	[SerializeField]
	private Region _region; //Field offset: 0x88
	private bool _isCurrentRegion; //Field offset: 0x8C

	public GameMode CurrentGameMode
	{
		 get { } //Length: 7
	}

	public private bool IsCurrentRegion
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private int QueueSize
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private Region RegionCode
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public RegionMatchMakingQueueVM() { }

	[CompilerGenerated]
	private bool <UpdateQueueSizes>b__11_0(MatchmakingQueueInfo info) { }

	public virtual void Create() { }

	public GameMode get_CurrentGameMode() { }

	public bool get_IsCurrentRegion() { }

	public int get_QueueSize() { }

	public Region get_RegionCode() { }

	public virtual void Initialize() { }

	private void OnRegionChanged(Variable regionVariable) { }

	public virtual void Release() { }

	private void set_IsCurrentRegion(bool value) { }

	private void set_QueueSize(int value) { }

	private void set_RegionCode(Region value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	[IteratorStateMachine(typeof(<UpdateQueueSizes>d__11))]
	private IEnumerator<Single> UpdateQueueSizes() { }

}

