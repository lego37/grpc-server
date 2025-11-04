namespace Uncapped.UI;

public class UIQuestsDailyWeeklyDialog : ViewModel, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <Coroutine_UpdateDailyTimer>d__64 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIQuestsDailyWeeklyDialog <>4__this; //Field offset: 0x18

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
		public <Coroutine_UpdateDailyTimer>d__64(int <>1__state) { }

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
	[SerializeField]
	private IntKey<Entitlement> _rewardCurrencyType; //Field offset: 0x60
	private QuestManager _questManager; //Field offset: 0x68
	private ServiceEventInformation _serviceEventInformation; //Field offset: 0x70
	private CoroutineHandle _dailyTimerUpdate; //Field offset: 0x78
	private IQuestFilter _dailyQuestFilter; //Field offset: 0x80
	private IQuestFilter _weeklyQuestFilter; //Field offset: 0x88
	private int _dailyActiveQuests; //Field offset: 0x90
	private int _dailyCompletedQuests; //Field offset: 0x94
	private int _weeklyActiveQuests; //Field offset: 0x98
	private int _weeklyCompletedQuests; //Field offset: 0x9C
	private QuestFilterType _dailyQuestFilterType; //Field offset: 0xA0
	private QuestFilterType _weeklyQuestFilterType; //Field offset: 0xA4
	private bool _hasNewDailyQuests; //Field offset: 0xA8
	private bool _hasNewWeeklyQuests; //Field offset: 0xA9
	private bool _hasNextDailyQuest; //Field offset: 0xAA
	private bool _hasNextWeeklyQuest; //Field offset: 0xAB
	private TimeSpan _timeTillDailyRefresh; //Field offset: 0xB0
	private TimeSpan _timeTillSeasonlyRefresh; //Field offset: 0xB8

	public private int DailyActiveQuests
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private int DailyCompletedQuests
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private QuestFilterType DailyQuestFilterType
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool HasNewDailyQuests
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool HasNewWeeklyQuests
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool HasNextDailyQuest
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool HasNextWeeklyQuest
	{
		 get { } //Length: 8
		private set { } //Length: 149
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

	public private int WeeklyActiveQuests
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private int WeeklyCompletedQuests
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private QuestFilterType WeeklyQuestFilterType
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public UIQuestsDailyWeeklyDialog() { }

	[IteratorStateMachine(typeof(<Coroutine_UpdateDailyTimer>d__64))]
	public IEnumerator<Single> Coroutine_UpdateDailyTimer() { }

	public int get_DailyActiveQuests() { }

	public int get_DailyCompletedQuests() { }

	public QuestFilterType get_DailyQuestFilterType() { }

	public bool get_HasNewDailyQuests() { }

	public bool get_HasNewWeeklyQuests() { }

	public bool get_HasNextDailyQuest() { }

	public bool get_HasNextWeeklyQuest() { }

	public TimeSpan get_TimeTillDailyRefresh() { }

	public TimeSpan get_TimeTillSeasonlyRefresh() { }

	public int get_WeeklyActiveQuests() { }

	public int get_WeeklyCompletedQuests() { }

	public QuestFilterType get_WeeklyQuestFilterType() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnDailyQuestFilterChange(int filter) { }

	public void OnDailyTabToggleOn() { }

	public void OnWeeklyQuestFilterChange(int filter) { }

	public void OnWeeklyTabToggleOn() { }

	public virtual void Release() { }

	private void set_DailyActiveQuests(int value) { }

	private void set_DailyCompletedQuests(int value) { }

	private void set_DailyQuestFilterType(QuestFilterType value) { }

	private void set_HasNewDailyQuests(bool value) { }

	private void set_HasNewWeeklyQuests(bool value) { }

	private void set_HasNextDailyQuest(bool value) { }

	private void set_HasNextWeeklyQuest(bool value) { }

	private void set_TimeTillDailyRefresh(TimeSpan value) { }

	private void set_TimeTillSeasonlyRefresh(TimeSpan value) { }

	private void set_WeeklyActiveQuests(int value) { }

	private void set_WeeklyCompletedQuests(int value) { }

	private void set_WeeklyQuestFilterType(QuestFilterType value) { }

	private void UpdateQuestLists() { }

}

