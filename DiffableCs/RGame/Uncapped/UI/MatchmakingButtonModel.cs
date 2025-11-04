namespace Uncapped.UI;

public class MatchmakingButtonModel : MatchmakingStateModel
{
	[CompilerGenerated]
	private readonly GameMode <GameMode>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <ForceHideRatingAndLeague>k__BackingField; //Field offset: 0x2C
	private IDeckSelector _deckSelector; //Field offset: 0x30
	private AccountService _accountService; //Field offset: 0x38

	public Deck Deck
	{
		 get { } //Length: 66
	}

	public bool ForceHideRatingAndLeague
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GameMode GameMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public MatchmakingButtonModel(ServiceManager serviceManager, SignalRouter signalRouter, GameMode gameMode, IDeckSelector deckSelector, bool forceHideRatingAndLeague = false) { }

	public Deck get_Deck() { }

	[CompilerGenerated]
	public bool get_ForceHideRatingAndLeague() { }

	[CompilerGenerated]
	public GameMode get_GameMode() { }

	public virtual void Observe(IModelObserver observer) { }

	public virtual void Unobserve(IModelObserver observer) { }

}

