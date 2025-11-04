namespace Uncapped.UI;

public class ShopProbabilityItemVM : ViewModel<ProbabilityItemModel>
{
	private IntKey<CosmeticSlotLabel> _category; //Field offset: 0x58
	private double _categoryDropChance; //Field offset: 0x60
	private double _commonDropChance; //Field offset: 0x68
	private double _rareDropChance; //Field offset: 0x70
	private double _legendaryDropChance; //Field offset: 0x78
	private double _epicDropChance; //Field offset: 0x80

	public private IntKey<CosmeticSlotLabel> Category
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private double CategoryDropChance
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public private double CommonDropChance
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public private double EpicDropChance
	{
		 get { } //Length: 9
		private set { } //Length: 137
	}

	public private double LegendaryDropChance
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public private double RareDropChance
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public ShopProbabilityItemVM() { }

	public IntKey<CosmeticSlotLabel> get_Category() { }

	public double get_CategoryDropChance() { }

	public double get_CommonDropChance() { }

	public double get_EpicDropChance() { }

	public double get_LegendaryDropChance() { }

	public double get_RareDropChance() { }

	protected virtual void RefreshViewModel() { }

	private void set_Category(IntKey<CosmeticSlotLabel> value) { }

	private void set_CategoryDropChance(double value) { }

	private void set_CommonDropChance(double value) { }

	private void set_EpicDropChance(double value) { }

	private void set_LegendaryDropChance(double value) { }

	private void set_RareDropChance(double value) { }

}

