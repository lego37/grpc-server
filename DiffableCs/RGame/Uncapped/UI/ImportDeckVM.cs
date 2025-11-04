namespace Uncapped.UI;

public class ImportDeckVM : ViewModel<String>, IInjectMenuDependencies
{
	[SerializeField]
	private DeckVM _deckVM; //Field offset: 0x58
	[SerializeField]
	private TMP_InputField _hexCodeInput; //Field offset: 0x60
	private bool _isValidHexString; //Field offset: 0x68
	private bool _isValidDeck; //Field offset: 0x69
	private bool _isDeckEmpty; //Field offset: 0x6A
	private bool _isMissingUnitsWhileMatchmaking; //Field offset: 0x6B
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x70
	private AccountService _accountService; //Field offset: 0x78
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0x80
	private SignalRouter _signalRouter; //Field offset: 0x88
	private IDeckSelector _deckSelector; //Field offset: 0x90
	private LocalDeckStorage _localDeckStorage; //Field offset: 0x98
	private IMenuFlowController _menuFlowController; //Field offset: 0xA0
	private Deck _deck; //Field offset: 0xA8

	public bool CanImport
	{
		 get { } //Length: 29
	}

	public private bool IsDeckEmpty
	{
		 get { } //Length: 5
		private set { } //Length: 208
	}

	public private bool IsMissingUnitsWhileMatchmaking
	{
		 get { } //Length: 5
		private set { } //Length: 208
	}

	public private bool IsValidDeck
	{
		 get { } //Length: 5
		private set { } //Length: 208
	}

	public private bool IsValidHexString
	{
		 get { } //Length: 5
		private set { } //Length: 208
	}

	public ImportDeckVM() { }

	public bool get_CanImport() { }

	public bool get_IsDeckEmpty() { }

	public bool get_IsMissingUnitsWhileMatchmaking() { }

	public bool get_IsValidDeck() { }

	public bool get_IsValidHexString() { }

	public void ImportDeck() { }

	public virtual void Initialize() { }

	private void OnMatchmakingStatusChanged(MatchmakingStatusSignal signal) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_IsDeckEmpty(bool value) { }

	private void set_IsMissingUnitsWhileMatchmaking(bool value) { }

	private void set_IsValidDeck(bool value) { }

	private void set_IsValidHexString(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	public void UpdateDeck(string hexString) { }

	private void UpdateMatchmaking() { }

}

