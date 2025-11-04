namespace Uncapped.UI;

public class DeckRotationVM : ViewModel, ICreateHandler, IInjectMenuDependencies
{
	[SerializeField]
	private DeckVM _previousDeck; //Field offset: 0x50
	[SerializeField]
	private DeckVM _newDeck; //Field offset: 0x58
	private UnitDeckSlotRotationReplacedVM[] _unitsReplaced; //Field offset: 0x60
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x68
	private AccountService _accountService; //Field offset: 0x70
	private IDeckSelector _deckSelector; //Field offset: 0x78
	private IUIObjectPool _uiPool; //Field offset: 0x80

	public DeckRotationVM() { }

	public virtual void Initialize() { }

	public void PurchaseMissingUnits() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	public void UpdateAndContinue() { }

}

