namespace Uncapped.UI;

public class InGamePlayerProfileVM : ViewModel<MatchPlayerProfileModel>, IInjectMenuDependencies, IInjectGameDependencies
{
	[SerializeField]
	private DeckVM _deckVM; //Field offset: 0x58
	[SerializeField]
	private CosmeticItemVM _portraitCosmeticVM; //Field offset: 0x60
	[SerializeField]
	private CosmeticItemVM _bannerCosmeticVM; //Field offset: 0x68
	private string _playerName; //Field offset: 0x70
	private string _playerRating; //Field offset: 0x78
	private ClientGlobalConfigDefinition _clientGlobalConfigDefinition; //Field offset: 0x80
	private Simulation _simulation; //Field offset: 0x88
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x90

	public DeckVM PlayerDeckVM
	{
		 get { } //Length: 5
	}

	public private string PlayerName
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private string PlayerRating
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public InGamePlayerProfileVM() { }

	public DeckVM get_PlayerDeckVM() { }

	public string get_PlayerName() { }

	public string get_PlayerRating() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	private void set_PlayerName(string value) { }

	private void set_PlayerRating(string value) { }

}

