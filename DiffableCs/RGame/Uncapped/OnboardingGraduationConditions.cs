namespace Uncapped;

public class OnboardingGraduationConditions
{
	[SerializeField]
	private ulong _totalGamesPlayed; //Field offset: 0x10
	[SerializeField]
	private ulong _totalRankedGamesPlayed; //Field offset: 0x18
	[SerializeField]
	private int _externalRatingThreshold; //Field offset: 0x20

	public int ExternalRatingThreshold
	{
		 get { } //Length: 4
	}

	public ulong TotalGamesPlayed
	{
		 get { } //Length: 5
	}

	public ulong TotalRankedGamesPlayed
	{
		 get { } //Length: 5
	}

	public OnboardingGraduationConditions() { }

	public int get_ExternalRatingThreshold() { }

	public ulong get_TotalGamesPlayed() { }

	public ulong get_TotalRankedGamesPlayed() { }

	public OnboardingGraduationConditions ToProto() { }

}

