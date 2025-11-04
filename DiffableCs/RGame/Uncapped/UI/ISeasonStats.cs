namespace Uncapped.UI;

public interface ISeasonStats
{

	public GameMode GameMode
	{
		 get { } //Length: 0
	}

	public MatchmakingLeague League
	{
		 get { } //Length: 0
	}

	public int Rank
	{
		 get { } //Length: 0
	}

	public int Rating
	{
		 get { } //Length: 0
	}

	public int Season
	{
		 get { } //Length: 0
	}

	public GameMode get_GameMode() { }

	public MatchmakingLeague get_League() { }

	public int get_Rank() { }

	public int get_Rating() { }

	public int get_Season() { }

}

