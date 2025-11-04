namespace Uncapped.UI;

public class UnitDeckSlotRotationReplacedVM : ViewModel<DeckRotationUnitReplacedItemModel>
{
	private bool _isReplaced; //Field offset: 0x58

	public private bool IsReplaced
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public UnitDeckSlotRotationReplacedVM() { }

	public bool get_IsReplaced() { }

	protected virtual void RefreshViewModel() { }

	private void set_IsReplaced(bool value) { }

}

