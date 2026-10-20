namespace Uncapped;

public class LocalDeckStorage
{
	public Deck SelectedDeck; //Field offset: 0x10
	public List<Deck> Decks; //Field offset: 0x18

	public LocalDeckStorage() { }

	public static LocalDeckStorage Load() { }

	public static void Save(LocalDeckStorage storage) { }

	public void Save() { }

}

