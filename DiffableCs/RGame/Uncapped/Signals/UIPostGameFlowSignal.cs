namespace Uncapped.Signals;

public struct UIPostGameFlowSignal
{
	internal enum PostGameScreens
	{
		None = 0,
		MatchResult = 1,
		ProvingGroundsRewards = 2,
		LeaguePromotion = 3,
		QuestProgress = 4,
		BattlePassRewards = 5,
		AdditionalRewardsGranted = 6,
		End = 7,
	}

	public PostGameScreens Next; //Field offset: 0x0

}

