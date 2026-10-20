namespace Uncapped.UI;

public class DailyRewardDialogVM : ViewModel<NewPlayerDailyRewardsRuntime>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <ProcessTimeUpdate>d__20 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public DailyRewardDialogVM <>4__this; //Field offset: 0x18
		private DateTime <nextRewardTime>5__2; //Field offset: 0x20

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
		public <ProcessTimeUpdate>d__20(int <>1__state) { }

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

	private IUIObjectPool _pool; //Field offset: 0x58
	private TailoredUXManager _tailoredUXManager; //Field offset: 0x60
	private ServiceManager _serviceManager; //Field offset: 0x68
	private List<DailyRewardItemVM> _rewardVMs; //Field offset: 0x70
	private List<UInt32> _justAcquiredRewardIds; //Field offset: 0x78
	private CoroutineHandle _rewardTimeHandle; //Field offset: 0x80
	[SerializeField]
	private RectTransform _rewardsContainer; //Field offset: 0x88
	private TimeSpan _nextRewardCountdown; //Field offset: 0x90
	private bool _hasNextReward; //Field offset: 0x98

	public bool HasNextReward
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public TimeSpan NextRewardCountdown
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public DailyRewardDialogVM() { }

	private void AccountService_OnServiceEvent() { }

	private void ClearRewardItemVMs() { }

	private static NewPlayerDailyRewardsRuntime CreateMockModel(IMenuDependenciesProvider menuDependencies) { }

	public bool get_HasNextReward() { }

	public TimeSpan get_NextRewardCountdown() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnUserDismissDialog() { }

	[IteratorStateMachine(typeof(<ProcessTimeUpdate>d__20))]
	private IEnumerator<Single> ProcessTimeUpdate() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_HasNextReward(bool value) { }

	public void set_NextRewardCountdown(TimeSpan value) { }

}

