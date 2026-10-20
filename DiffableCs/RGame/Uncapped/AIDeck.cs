namespace Uncapped;

public class AIDeck
{
	internal enum DeckType
	{
		Custom = 0,
		CharacterPreset = 1,
		DeckPreset = 2,
	}

	public DeckType Type; //Field offset: 0x10
	[SerializeField]
	private Deck _deck; //Field offset: 0x18
	[SerializeField]
	private IntKey<AICharacter> _characterPreset; //Field offset: 0x20
	[SerializeField]
	private IntKey<AIDeckPreset> _deckPreset; //Field offset: 0x24
	private Deck _deckPreview; //Field offset: 0x28

	public IntKey<AICharacter> CharacterPreset
	{
		 get { } //Length: 4
	}

	public Deck Deck
	{
		 get { } //Length: 5
	}

	public IntKey<AIDeckPreset> DeckPreset
	{
		 get { } //Length: 4
	}

	public Deck DeckPreview
	{
		 get { } //Length: 5
	}

	public AIDeck() { }

	public IntKey<AICharacter> get_CharacterPreset() { }

	public Deck get_Deck() { }

	public IntKey<AIDeckPreset> get_DeckPreset() { }

	public Deck get_DeckPreview() { }

	public Deck GetDeck() { }

	private Deck GetDeckByCharacterId(IntKey<AICharacter> characterId) { }

	private Deck GetDeckByPresetId(IntKey<AIDeckPreset> presetId) { }

	public AIDeck ToProto() { }

}

