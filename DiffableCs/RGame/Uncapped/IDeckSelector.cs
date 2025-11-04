namespace Uncapped;

public interface IDeckSelector
{

	public Action DeckChanged
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Deck SelectedDeck
	{
		 get { } //Length: 0
	}

	public Action get_DeckChanged() { }

	public Deck get_SelectedDeck() { }

	public void set_DeckChanged(Action value) { }

}

