namespace Uncapped.UI;

public class DeckRecommendationDialogVM : ViewModel, IInjectMenuDependencies
{
	[SerializeField]
	private DeckRecommendationVM[] _deckRecommendationVMs; //Field offset: 0x50
	[SerializeField]
	private UITab[] _deckTabs; //Field offset: 0x58
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x60
	private IDeckSelector _deckSelector; //Field offset: 0x68
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x70
	private AccountService _accountService; //Field offset: 0x78
	private IMenuFlowController _menuFlowController; //Field offset: 0x80
	private SignalRouter _signalRouter; //Field offset: 0x88

	public DeckRecommendationDialogVM() { }

	private int GetCurrentlySelectedDeckIndex() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnAnyRecommendedDeckClicked() { }

	public void OnCancel() { }

	public void OnLoadDeck() { }

}

