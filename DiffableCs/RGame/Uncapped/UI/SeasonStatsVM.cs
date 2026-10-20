namespace Uncapped.UI;

public class SeasonStatsVM : ViewModel<ISeasonStats>
{
	private MatchmakingLeague _league; //Field offset: 0x58
	private GameMode _queueType; //Field offset: 0x5C
	private int _rank; //Field offset: 0x60
	private int _rating; //Field offset: 0x64
	private int _season; //Field offset: 0x68
	private bool _showRank; //Field offset: 0x6C

	public private MatchmakingLeague League
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private GameMode QueueType
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private int Rank
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private int Rating
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private int Season
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private bool ShowRank
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public SeasonStatsVM() { }

	public MatchmakingLeague get_League() { }

	public GameMode get_QueueType() { }

	public int get_Rank() { }

	public int get_Rating() { }

	public int get_Season() { }

	public bool get_ShowRank() { }

	protected virtual void RefreshViewModel() { }

	private void set_League(MatchmakingLeague value) { }

	private void set_QueueType(GameMode value) { }

	private void set_Rank(int value) { }

	private void set_Rating(int value) { }

	private void set_Season(int value) { }

	private void set_ShowRank(bool value) { }

}

