namespace Uncapped;

public class ProvingGroundsRuntime : ProgressionRuntime
{
	private IDeckSelector _deckSelector; //Field offset: 0x78
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x80
	private AccountService _accountService; //Field offset: 0x88
	private ProgressionKey _provingGroundsKey; //Field offset: 0x90
	private CriterionStat _provingGroundsStat; //Field offset: 0x98
	private bool _shouldPopulateDeckOnStaticDataAvailable; //Field offset: 0x9C
	[CompilerGenerated]
	private ProvingGroundsBotMatchController <BotMatchController>k__BackingField; //Field offset: 0xA0

	public private ProvingGroundsBotMatchController BotMatchController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool IsActive
	{
		 get { } //Length: 50
	}

	public bool IsComplete
	{
		 get { } //Length: 50
	}

	public bool MaxProgressionReached
	{
		 get { } //Length: 50
	}

	public ProvingGroundsRuntime() { }

	private void ClearBotMatchSettingOnProvingGroundsComplete() { }

	public void DebugClearProgression() { }

	public void FromProto(ProgressionRuntimeState message, StatSourceCollection statCollection, StateUpdateSource source) { }

	[CompilerGenerated]
	public ProvingGroundsBotMatchController get_BotMatchController() { }

	public bool get_IsActive() { }

	public bool get_IsComplete() { }

	public bool get_MaxProgressionReached() { }

	public Reward GetNewlyGrantedAdditionalReward(EndOfGameProgressionReward reward) { }

	public void HandleApplicationQuit() { }

	public void Init(IMenuDependenciesProvider menuDeps) { }

	public virtual bool IsSubscribed() { }

	private void OnStaticGameDataUpdated(StaticGameData staticGameData) { }

	private void OnSteamInventoryUpdated(SteamInventoryUpdatedSignal _) { }

	private void PopulateDeckWithAvailableUnits(StaticGameData staticGameData) { }

	private void PopulateDeckWithFreeUnits(StaticGameData staticGameData) { }

	[CompilerGenerated]
	private void set_BotMatchController(ProvingGroundsBotMatchController value) { }

	public bool ShowProvingGroundsPostGameUI(bool justWonMatch) { }

	public virtual uint SubscriptionPrice() { }

	public void UpdateState(ProgressionState updatedState, StateUpdateSource source) { }

	public bool WereAdditionalRewardsGranted(List<EndOfGameProgressionReward> newRewards) { }

}

