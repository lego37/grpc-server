namespace Uncapped;

public class LocalAIDeckSelector : IDeckSelector
{
	[CompilerGenerated]
	private Action <DeckChanged>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Deck <SelectedDeck>k__BackingField; //Field offset: 0x18

	public override Action DeckChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override Deck SelectedDeck
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public LocalAIDeckSelector(Deck selectedDeck) { }

	[CompilerGenerated]
	public override Action get_DeckChanged() { }

	[CompilerGenerated]
	public override Deck get_SelectedDeck() { }

	[CompilerGenerated]
	public override void set_DeckChanged(Action value) { }

	[CompilerGenerated]
	public void set_SelectedDeck(Deck value) { }

}

