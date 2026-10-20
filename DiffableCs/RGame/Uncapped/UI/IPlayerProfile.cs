namespace Uncapped.UI;

public interface IPlayerProfile
{

	public ISeasonStats[] PreviousSeasonStats
	{
		 get { } //Length: 0
	}

	public ISeasonStats Stats1v1
	{
		 get { } //Length: 0
	}

	public ISeasonStats Stats2v2
	{
		 get { } //Length: 0
	}

	public ISeasonStats Stats2v2Arranged
	{
		 get { } //Length: 0
	}

	public int TotalSeasonLevels
	{
		 get { } //Length: 0
	}

	public int TotalWins
	{
		 get { } //Length: 0
	}

	public ISeasonStats[] get_PreviousSeasonStats() { }

	public ISeasonStats get_Stats1v1() { }

	public ISeasonStats get_Stats2v2() { }

	public ISeasonStats get_Stats2v2Arranged() { }

	public int get_TotalSeasonLevels() { }

	public int get_TotalWins() { }

}

