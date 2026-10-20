namespace Uncapped.UI;

public class LootboxPreviewVM : ViewModel<EntitlementModel>
{
	private IntKey<Entitlement> _intKey; //Field offset: 0x58
	private RarityType _rarity; //Field offset: 0x5C
	private Sprite _sprite; //Field offset: 0x60

	public IntKey<Entitlement> IntKey
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public RarityType Rarity
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public Sprite Sprite
	{
		 get { } //Length: 5
		 set { } //Length: 145
	}

	public LootboxPreviewVM() { }

	public IntKey<Entitlement> get_IntKey() { }

	public RarityType get_Rarity() { }

	public Sprite get_Sprite() { }

	protected virtual void RefreshViewModel() { }

	public void set_IntKey(IntKey<Entitlement> value) { }

	public void set_Rarity(RarityType value) { }

	public void set_Sprite(Sprite value) { }

}

