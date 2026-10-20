namespace Uncapped.UI;

public class MatchmakingStateModel : IObservableModel
{
	protected FrontServerIntegration _matchmakingFrontEnd; //Field offset: 0x10
	protected SignalRouter _signalRouter; //Field offset: 0x18
	private Action _modelChanged; //Field offset: 0x20

	public bool CurrentlyInQueue
	{
		 get { } //Length: 51
	}

	public DateTime CurrentServerTime
	{
		 get { } //Length: 29
	}

	public bool HasSentPendingCustomGameInvite
	{
		 get { } //Length: 29
	}

	public GameMode MatchmakingGameMode
	{
		 get { } //Length: 49
	}

	public MatchmakingStatus MatchmakingStatus
	{
		 get { } //Length: 29
	}

	public Party Party
	{
		 get { } //Length: 30
	}

	public PartyInvite PartyInvite
	{
		 get { } //Length: 29
	}

	public List<MatchmakingPartyMember> PartyMembers
	{
		 get { } //Length: 30
	}

	public int PendingPartyInviteCount
	{
		 get { } //Length: 74
	}

	public PlayerHandleWithName PlayerHandle
	{
		 get { } //Length: 39
	}

	public DateTime TimeEnteredQueue
	{
		 get { } //Length: 30
	}

	public MatchmakingStateModel(FrontServerIntegration frontend, SignalRouter signalRouter) { }

	public bool get_CurrentlyInQueue() { }

	public DateTime get_CurrentServerTime() { }

	public bool get_HasSentPendingCustomGameInvite() { }

	public GameMode get_MatchmakingGameMode() { }

	public MatchmakingStatus get_MatchmakingStatus() { }

	public Party get_Party() { }

	public PartyInvite get_PartyInvite() { }

	public List<MatchmakingPartyMember> get_PartyMembers() { }

	public int get_PendingPartyInviteCount() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	public DateTime get_TimeEnteredQueue() { }

	public override void Observe(IModelObserver observer) { }

	public override void Unobserve(IModelObserver observer) { }

}

