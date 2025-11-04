namespace Uncapped.UI;

public class LeaguePromotionVM : ViewModel<LeaguePromotionModel>, IInjectMenuDependencies
{
	private MatchmakingLeague _leagueLevel; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private NavigationStack _navigationStack; //Field offset: 0x68

	public private MatchmakingLeague LeagueLevel
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public LeaguePromotionVM() { }

	public MatchmakingLeague get_LeagueLevel() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnContinue() { }

	protected virtual void RefreshViewModel() { }

	private void set_LeagueLevel(MatchmakingLeague value) { }

}

