namespace Uncapped.UI;

public class DeckTipVM : ViewModel<DeckTipModel>
{
	private LocalizedString _tipString; //Field offset: 0x58
	private Sprite _tipImage; //Field offset: 0x60

	public private Sprite TipImage
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private LocalizedString TipString
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public DeckTipVM() { }

	public Sprite get_TipImage() { }

	public LocalizedString get_TipString() { }

	protected virtual void RefreshViewModel() { }

	private void set_TipImage(Sprite value) { }

	private void set_TipString(LocalizedString value) { }

}

