namespace Uncapped.UI;

public class PlayerProfileVM : ViewModel<PlayerProfileModel>, IInjectMenuDependencies
{
	[SerializeField]
	private DeckVM _deckVM; //Field offset: 0x58
	[Header("Current Season Stats")]
	[SerializeField]
	private SeasonStatsVM _1v1VM; //Field offset: 0x60
	[SerializeField]
	private SeasonStatsVM _2v2VM; //Field offset: 0x68
	[SerializeField]
	private SeasonStatsVM _2v2ArrangedVM; //Field offset: 0x70
	[SerializeField]
	private SeasonStatsVM _highestCurrentStatsVM; //Field offset: 0x78
	[Header("Previous Season Stats")]
	[SerializeField]
	private SeasonBadgesVM _seasonBadgesVM; //Field offset: 0x80
	[SerializeField]
	private SeasonStatsVM _highestAllTimeStatsVM; //Field offset: 0x88
	private ServiceManager _serviceManager; //Field offset: 0x90
	private string _playerName; //Field offset: 0x98
	private bool _isSubscribed; //Field offset: 0xA0
	private int _totalWins; //Field offset: 0xA4
	private int _totalSeasonLevels; //Field offset: 0xA8
	private int _timesReachedHighestLeague; //Field offset: 0xAC

	public private bool IsSubscribed
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private string PlayerName
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public private int TimesReachedHighestLeague
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private int TotalSeasonLevels
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private int TotalWins
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public PlayerProfileVM() { }

	public bool get_IsSubscribed() { }

	public string get_PlayerName() { }

	public int get_TimesReachedHighestLeague() { }

	public int get_TotalSeasonLevels() { }

	public int get_TotalWins() { }

	protected virtual void RefreshViewModel() { }

	private void set_IsSubscribed(bool value) { }

	private void set_PlayerName(string value) { }

	private void set_TimesReachedHighestLeague(int value) { }

	private void set_TotalSeasonLevels(int value) { }

	private void set_TotalWins(int value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

