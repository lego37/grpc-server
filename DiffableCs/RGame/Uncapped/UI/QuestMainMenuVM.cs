namespace Uncapped.UI;

public class QuestMainMenuVM : ViewModel, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <Coroutine_UpdateDailyTimer>d__27 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public QuestMainMenuVM <>4__this; //Field offset: 0x18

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
		public <Coroutine_UpdateDailyTimer>d__27(int <>1__state) { }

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
	private QuestListVM _dailyQuestList; //Field offset: 0x50
	[SerializeField]
	private QuestListVM _weeklyQuestList; //Field offset: 0x58
	private QuestManager _questManager; //Field offset: 0x60
	private FrontServerIntegration _frontServer; //Field offset: 0x68
	private ServiceEventInformation _serviceEventInformation; //Field offset: 0x70
	private CoroutineHandle _questTimerUpdate; //Field offset: 0x78
	private bool _hasNextDailyQuest; //Field offset: 0x7C
	private bool _hasNextWeeklyQuest; //Field offset: 0x7D
	private TimeSpan _timeTillDailyRefresh; //Field offset: 0x80
	private TimeSpan _timeTillSeasonlyRefresh; //Field offset: 0x88

	public private bool HasNextDailyQuest
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool HasNextWeeklyQuest
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private TimeSpan TimeTillDailyRefresh
	{
		 get { } //Length: 8
		private set { } //Length: 136
	}

	public private TimeSpan TimeTillSeasonlyRefresh
	{
		 get { } //Length: 8
		private set { } //Length: 136
	}

	public QuestMainMenuVM() { }

	[IteratorStateMachine(typeof(<Coroutine_UpdateDailyTimer>d__27))]
	public IEnumerator<Single> Coroutine_UpdateDailyTimer() { }

	public bool get_HasNextDailyQuest() { }

	public bool get_HasNextWeeklyQuest() { }

	public TimeSpan get_TimeTillDailyRefresh() { }

	public TimeSpan get_TimeTillSeasonlyRefresh() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	private void OnReconcileProgression(ReconcileProgressionResponse _) { }

	public virtual void Release() { }

	private void set_HasNextDailyQuest(bool value) { }

	private void set_HasNextWeeklyQuest(bool value) { }

	private void set_TimeTillDailyRefresh(TimeSpan value) { }

	private void set_TimeTillSeasonlyRefresh(TimeSpan value) { }

	private void UpdateQuestLists() { }

}

