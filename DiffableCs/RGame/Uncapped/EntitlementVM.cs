namespace Uncapped;

public class EntitlementVM : ViewModel<EntitlementModel>, IInjectMenuDependencies
{
	[SerializeField]
	[Tooltip("Option VM when you need to display info about what is necessary to unlock this entitlement, or navigate to the place to unlock it")]
	private EntitlementUnlockSourceVM _entitlementUnlockSourceVM; //Field offset: 0x58
	protected SignalRouter _signalRouter; //Field offset: 0x60
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x68
	private IntKey<Entitlement> _intKey; //Field offset: 0x70
	private RarityType _rarity; //Field offset: 0x74
	private string _name; //Field offset: 0x78
	private EntitlementType _itemType; //Field offset: 0x80
	private SteamPrice _price; //Field offset: 0x84
	private bool _hasItem; //Field offset: 0x88
	private int _quantityOwned; //Field offset: 0x8C
	private int _hardCurrencyPrice; //Field offset: 0x90
	private int _softCurrencyPrice; //Field offset: 0x94
	private bool _isCBTOnly; //Field offset: 0x98

	public int HardCurrencyPrice
	{
		 get { } //Length: 7
		 set { } //Length: 209
	}

	public bool HasHardCurrencyPrice
	{
		 get { } //Length: 11
	}

	public bool HasItem
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool HasSoftCurrencyPrice
	{
		 get { } //Length: 11
	}

	public IntKey<Entitlement> IntKey
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public private bool IsCBTOnly
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public EntitlementType ItemType
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 145
	}

	public SteamPrice Price
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public int QuantityOwned
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public RarityType Rarity
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public int SoftCurrencyPrice
	{
		 get { } //Length: 7
		 set { } //Length: 209
	}

	public EntitlementVM() { }

	public int get_HardCurrencyPrice() { }

	public bool get_HasHardCurrencyPrice() { }

	public bool get_HasItem() { }

	public bool get_HasSoftCurrencyPrice() { }

	public IntKey<Entitlement> get_IntKey() { }

	public bool get_IsCBTOnly() { }

	public EntitlementType get_ItemType() { }

	public string get_Name() { }

	public SteamPrice get_Price() { }

	public int get_QuantityOwned() { }

	public RarityType get_Rarity() { }

	public int get_SoftCurrencyPrice() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public void set_HardCurrencyPrice(int value) { }

	public void set_HasItem(bool value) { }

	public void set_IntKey(IntKey<Entitlement> value) { }

	private void set_IsCBTOnly(bool value) { }

	public void set_ItemType(EntitlementType value) { }

	public void set_Name(string value) { }

	public void set_Price(SteamPrice value) { }

	public void set_QuantityOwned(int value) { }

	public void set_Rarity(RarityType value) { }

	public void set_SoftCurrencyPrice(int value) { }

}

