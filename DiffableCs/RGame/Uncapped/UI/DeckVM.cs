namespace Uncapped.UI;

public class DeckVM : ViewModel<Deck>
{
	private UnitDeckSlotVM[] _unitDeckSlotVMs; //Field offset: 0x58
	private AbilityDeckSlotVM[] _abilityDeckSlotVMs; //Field offset: 0x60

	public AbilityDeckSlotVM[] AbilitySlotVMs
	{
		 get { } //Length: 5
	}

	public UnitDeckSlotVM[] UnitDeckSlotVMs
	{
		 get { } //Length: 5
	}

	public DeckVM() { }

	public void CopyDeck() { }

	public virtual void Create() { }

	public AbilityDeckSlotVM[] get_AbilitySlotVMs() { }

	public UnitDeckSlotVM[] get_UnitDeckSlotVMs() { }

	protected virtual void RefreshViewModel() { }

	public void UpdateUnitDeckSlotsCounterStatus(EntityConfig sourceUnit) { }

}

