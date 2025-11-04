namespace Uncapped;

public class EntitlementConfig
{
	private InventoryDef _inventoryDef; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsCBTOnly>k__BackingField; //Field offset: 0x18
	private EntitlementItemType _entitlementItemType; //Field offset: 0x1C
	private IntKey<CosmeticItem> _cosmeticKey; //Field offset: 0x20
	private IntKey<UnitType> _entityKey; //Field offset: 0x24
	private List<EntitlementExchangeCost> _entitlementExchangeCosts; //Field offset: 0x28
	private int _softCurrencyCost; //Field offset: 0x30
	private int _hardCurrencyCost; //Field offset: 0x34
	private RarityType _rarity; //Field offset: 0x38
	private EntitlementType _entitlementType; //Field offset: 0x3C
	private SteamPrice _steamPrice; //Field offset: 0x40
	private RuntimeBundle _runtimeBundle; //Field offset: 0x48
	private RuntimeGeneratorStats _runtimeGeneratorStats; //Field offset: 0x50
	[CompilerGenerated]
	private List<IntKey`1<Entitlement>> <FoundInBundleCache>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private List<IntKey`1<Entitlement>> <FoundInGeneratorCache>k__BackingField; //Field offset: 0x60

	public IntKey<CosmeticItem> CosmeticKey
	{
		 get { } //Length: 4
	}

	public List<EntitlementExchangeCost> EntitlementExchangeCosts
	{
		 get { } //Length: 5
	}

	public EntitlementItemType EntitlementItemType
	{
		 get { } //Length: 4
	}

	public EntitlementType EntitlementType
	{
		 get { } //Length: 4
	}

	public IntKey<UnitType> EntityKey
	{
		 get { } //Length: 4
	}

	public private List<IntKey`1<Entitlement>> FoundInBundleCache
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private List<IntKey`1<Entitlement>> FoundInGeneratorCache
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public int HardCurrencyCost
	{
		 get { } //Length: 4
	}

	public private bool IsCBTOnly
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public IntKey<Entitlement> Key
	{
		 get { } //Length: 65
	}

	public string Name
	{
		 get { } //Length: 76
	}

	public RarityType Rarity
	{
		 get { } //Length: 4
	}

	public RuntimeBundle RuntimeBundle
	{
		 get { } //Length: 5
	}

	public RuntimeGeneratorStats RuntimeGeneratorStats
	{
		 get { } //Length: 5
	}

	public int SoftCurrencyCost
	{
		 get { } //Length: 4
	}

	public SteamPrice SteamPrice
	{
		 get { } //Length: 4
	}

	public EntitlementConfig(InventoryDef inventoryDef) { }

	private void AssertEntitlementIsNotAlreadyClaimed(IIntKey key) { }

	public IntKey<CosmeticItem> get_CosmeticKey() { }

	public List<EntitlementExchangeCost> get_EntitlementExchangeCosts() { }

	public EntitlementItemType get_EntitlementItemType() { }

	public EntitlementType get_EntitlementType() { }

	public IntKey<UnitType> get_EntityKey() { }

	[CompilerGenerated]
	public List<IntKey`1<Entitlement>> get_FoundInBundleCache() { }

	[CompilerGenerated]
	public List<IntKey`1<Entitlement>> get_FoundInGeneratorCache() { }

	public int get_HardCurrencyCost() { }

	[CompilerGenerated]
	public bool get_IsCBTOnly() { }

	public IntKey<Entitlement> get_Key() { }

	public string get_Name() { }

	public RarityType get_Rarity() { }

	public RuntimeBundle get_RuntimeBundle() { }

	public RuntimeGeneratorStats get_RuntimeGeneratorStats() { }

	public int get_SoftCurrencyCost() { }

	public SteamPrice get_SteamPrice() { }

	public bool IsOwned() { }

	public bool IsPurchasable() { }

	public void PostLoadEntitlementAssignAsCosmetic(IntKey<CosmeticItem> cosmeticKey) { }

	public void PostLoadEntitlementAssignAsUnit(IntKey<UnitType> entityKey) { }

	public void PostLoadEntitlementFoundInBundle(IntKey<Entitlement> entitlementKey) { }

	public void PostLoadEntitlementFoundInGenerator(IntKey<Entitlement> entitlementKey) { }

	[CompilerGenerated]
	private void set_FoundInBundleCache(List<IntKey`1<Entitlement>> value) { }

	[CompilerGenerated]
	private void set_FoundInGeneratorCache(List<IntKey`1<Entitlement>> value) { }

	[CompilerGenerated]
	private void set_IsCBTOnly(bool value) { }

	public void SteamInventorySetCBTOnlyFlag(bool isCBTOnly) { }

	public bool TryGetEntitlementExchangeCost(SteamDigitalCurrencyType currencyType, out EntitlementExchangeCost outCost) { }

	public bool TryGetEntitlementExchangeCost(IntKey<Entitlement> exchangeEntitlement, out EntitlementExchangeCost outCost) { }

}

