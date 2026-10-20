namespace Uncapped.UI;

public class LoadSaveDeckItemVM : ViewModel<LoadSaveDeckItemModel>
{
	[SerializeField]
	private DeckVM _deckVM; //Field offset: 0x58
	private bool _hasDeck; //Field offset: 0x60
	private bool _isInteractable; //Field offset: 0x61
	private bool _isSelected; //Field offset: 0x62
	[CompilerGenerated]
	private Action<Int32> DeckSelected; //Field offset: 0x68
	[CompilerGenerated]
	private Action<Int32> DeckSelectionConfirmed; //Field offset: 0x70

	public event Action<Int32> DeckSelected
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event Action<Int32> DeckSelectionConfirmed
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public private bool HasDeck
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool IsInteractable
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool IsSelected
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public LoadSaveDeckItemVM() { }

	[CompilerGenerated]
	public void add_DeckSelected(Action<Int32> value) { }

	[CompilerGenerated]
	public void add_DeckSelectionConfirmed(Action<Int32> value) { }

	public void ConfirmDeck() { }

	public bool get_HasDeck() { }

	public bool get_IsInteractable() { }

	public bool get_IsSelected() { }

	protected virtual void RefreshViewModel() { }

	[CompilerGenerated]
	public void remove_DeckSelected(Action<Int32> value) { }

	[CompilerGenerated]
	public void remove_DeckSelectionConfirmed(Action<Int32> value) { }

	public void SelectDeck() { }

	private void set_HasDeck(bool value) { }

	private void set_IsInteractable(bool value) { }

	private void set_IsSelected(bool value) { }

}

