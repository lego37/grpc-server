namespace Uncapped.UI;

public class LoadSaveDeckVM : ViewModel<LoadSaveDeckModel>, IInjectMenuDependencies, ISerializableModelReceiver
{
	internal enum ModeType
	{
		Save = 0,
		Load = 1,
	}

	[SerializeField]
	private LoadSaveDeckItemVM[] _deckButtons; //Field offset: 0x58
	[SerializeField]
	private ShowUIObject<ModalConfirmVM> _confirmSaveOverwritePrompt; //Field offset: 0x60
	[SerializeField]
	[Tooltip("Responses to trigger when a deck is saved.")]
	[UIEventConfig]
	private UIEventConfigList _onDeckSaved; //Field offset: 0x68
	[SerializeField]
	[Tooltip("Responses to trigger when a deck is loaded.")]
	[UIEventConfig]
	private UIEventConfigList _onDeckLoaded; //Field offset: 0x70
	private ModeType _mode; //Field offset: 0x78
	private bool _canConfirm; //Field offset: 0x7C
	private ConfirmError _confirmError; //Field offset: 0x80
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x88
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0x90
	private SignalRouter _signalRouter; //Field offset: 0x98
	private IDeckSelector _deckSelector; //Field offset: 0xA0
	private LocalDeckStorage _localDeckStorage; //Field offset: 0xA8
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xB0
	private AccountService _accountService; //Field offset: 0xB8
	private CustomGameLobbyManager _customGameLobbyManager; //Field offset: 0xC0
	private IUIObjectPool _pool; //Field offset: 0xC8
	private IMenuFlowController _menuFlowController; //Field offset: 0xD0
	private IAudioManager _audioManager; //Field offset: 0xD8

	public private bool CanConfirm
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private ConfirmError ConfirmError
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private ModeType Mode
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public LoadSaveDeckVM() { }

	[CompilerGenerated]
	private Deck <Save>g__AppendCustomDeck|36_0() { }

	protected void ConfirmPressed() { }

	public bool get_CanConfirm() { }

	public ConfirmError get_ConfirmError() { }

	public ModeType get_Mode() { }

	public virtual void Initialize() { }

	private void Load() { }

	private void OnDeckSelected(int index) { }

	private void OnDeckSelectionConfirmed(int index) { }

	private void OnMatchmakingStatusChanged(MatchmakingStatusSignal signal) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void ReplaceEmptyDeckWithPremadeDeck(int deckButtonIndex, ref Deck deck) { }

	private void Save() { }

	private void set_CanConfirm(bool value) { }

	private void set_ConfirmError(ConfirmError value) { }

	private void set_Mode(ModeType value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private override void Uncapped.UI.ISerializableModelReceiver.UpdateModel(ISerializableModel iModel) { }

	private void UpdateCanConfirm() { }

}

