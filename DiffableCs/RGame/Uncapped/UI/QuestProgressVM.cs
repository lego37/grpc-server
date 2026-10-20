namespace Uncapped.UI;

public class QuestProgressVM : ViewModel<QuestProgressModel>, IInjectMenuDependencies
{
	[SerializeField]
	private QuestListVM _dailyQuests; //Field offset: 0x58
	[SerializeField]
	private QuestListVM _weeklyQuests; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private ServiceManager _serviceManager; //Field offset: 0x70
	private NavigationStack _navigationStack; //Field offset: 0x78
	private MatchZeroXpReason _matchZeroXpReason; //Field offset: 0x80
	private ulong _matchXp; //Field offset: 0x88
	private ulong _matchXpBonus; //Field offset: 0x90
	private ulong _totalXpGained; //Field offset: 0x98

	public private ulong MatchXp
	{
		 get { } //Length: 8
		private set { } //Length: 136
	}

	public private ulong MatchXpBonus
	{
		 get { } //Length: 8
		private set { } //Length: 136
	}

	public private MatchZeroXpReason MatchZeroXpReason
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private ulong TotalXpGained
	{
		 get { } //Length: 8
		private set { } //Length: 136
	}

	public QuestProgressVM() { }

	public ulong get_MatchXp() { }

	public ulong get_MatchXpBonus() { }

	public MatchZeroXpReason get_MatchZeroXpReason() { }

	public ulong get_TotalXpGained() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnContinue() { }

	protected virtual void RefreshViewModel() { }

	private void set_MatchXp(ulong value) { }

	private void set_MatchXpBonus(ulong value) { }

	private void set_MatchZeroXpReason(MatchZeroXpReason value) { }

	private void set_TotalXpGained(ulong value) { }

}

