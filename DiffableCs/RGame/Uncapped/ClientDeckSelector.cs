namespace Uncapped;

public class ClientDeckSelector : IDeckSelector, IDisposable
{
	private LocalDeckStorage _localDeckStorage; //Field offset: 0x10
	private AccountService _accountService; //Field offset: 0x18
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x20
	[CompilerGenerated]
	private Action <DeckChanged>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Deck <SelectedDeck>k__BackingField; //Field offset: 0x30

	public override Action DeckChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public private override Deck SelectedDeck
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ClientDeckSelector(IMenuDependenciesProvider menuDependencies) { }

	public void ClearSavedDecks(CommandArg[] _) { }

	public void CommandCopyDeck(CommandArg[] _) { }

	public void CommandLoadDeck(CommandArg[] args) { }

	[CompilerGenerated]
	public override Action get_DeckChanged() { }

	[CompilerGenerated]
	public override Deck get_SelectedDeck() { }

	private Deck GetSelectedDeck(ClientGlobalConfigDefinition clientConfig, LocalDeckStorage localDeckStorage) { }

	private void OnDeckContentsChanged() { }

	private void OnFeatureFlagsUpdated(ValueTuple<UInt64, UInt64> flagsUpdated) { }

	public void SaveDecks(CommandArg[] _) { }

	[CompilerGenerated]
	public override void set_DeckChanged(Action value) { }

	[CompilerGenerated]
	private void set_SelectedDeck(Deck value) { }

	public void SetDeck(Deck deck) { }

	private override void System.IDisposable.Dispose() { }

}

