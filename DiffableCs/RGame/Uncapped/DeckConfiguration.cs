namespace Uncapped;

public class DeckConfiguration
{
	public const int DeckSize = 8; //Field offset: 0x0
	public const int ActiveAbilitiesSize = 4; //Field offset: 0x0
	[SerializeField]
	private DeckSlotFlags[] _deck; //Field offset: 0x10

	public DeckSlotFlags[] Deck
	{
		 get { } //Length: 5
	}

	public DeckConfiguration() { }

	public void FromProto(DeckConfig deckConfig) { }

	public DeckSlotFlags[] get_Deck() { }

	private void Reset() { }

	public DeckConfig ToProto() { }

}

