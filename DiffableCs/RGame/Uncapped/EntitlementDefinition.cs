namespace Uncapped;

public class EntitlementDefinition : ScriptableObject
{
	[SerializeField]
	[Tooltip("Player facing name for the item e.g. 'BattleAce' or 'HQ Skin' (this will eventually need to be localized)")]
	private string _devName; //Field offset: 0x18
	[SerializeField]
	private bool _hidden; //Field offset: 0x20
	[SerializeField]
	private RarityType _rarity; //Field offset: 0x24
	[SerializeField]
	private SteamPrice _price; //Field offset: 0x28
	[SerializeField]
	private EntitlementType _itemType; //Field offset: 0x2C
	[SerializeField]
	private GeneratorDefinition _generator; //Field offset: 0x30
	[SerializeField]
	private BundleDefinition _bundle; //Field offset: 0x38
	[SerializeField]
	private ExchangeRules _exchangeRules; //Field offset: 0x40

	public BundleDefinition Bundle
	{
		 get { } //Length: 5
	}

	public ExchangeRules ExchangeRules
	{
		 get { } //Length: 5
	}

	public GeneratorDefinition Generator
	{
		 get { } //Length: 5
	}

	public bool Hidden
	{
		 get { } //Length: 5
	}

	public EntitlementType ItemType
	{
		 get { } //Length: 4
	}

	public string Name
	{
		 get { } //Length: 5
	}

	public SteamPrice Price
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public RarityType Rarity
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public EntitlementDefinition() { }

	public BundleDefinition get_Bundle() { }

	public ExchangeRules get_ExchangeRules() { }

	public GeneratorDefinition get_Generator() { }

	public bool get_Hidden() { }

	public EntitlementType get_ItemType() { }

	public string get_Name() { }

	public SteamPrice get_Price() { }

	public RarityType get_Rarity() { }

	public void set_Price(SteamPrice value) { }

	public void set_Rarity(RarityType value) { }

	public virtual string ToString() { }

}

