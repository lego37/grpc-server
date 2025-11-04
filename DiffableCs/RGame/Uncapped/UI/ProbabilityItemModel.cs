namespace Uncapped.UI;

public class ProbabilityItemModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RuntimeGeneratorItem, Double> <>9__6_0; //Field offset: 0x8
		public static Func<RuntimeGeneratorItem, Double> <>9__7_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal double <.ctor>b__6_0(RuntimeGeneratorItem item) { }

		internal double <CalculateDropChance>b__7_1(RuntimeGeneratorItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public RarityType rarity; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal bool <CalculateDropChance>b__0(RuntimeGeneratorItem item) { }

	}

	public IntKey<CosmeticSlotLabel> Category; //Field offset: 0x10
	public double CategoryDropChance; //Field offset: 0x18
	public double CommonDropChance; //Field offset: 0x20
	public double RareDropChance; //Field offset: 0x28
	public double LegendaryDropChance; //Field offset: 0x30
	public double EpicDropChance; //Field offset: 0x38

	public ProbabilityItemModel(IntKey<CosmeticSlotLabel> category, List<RuntimeGeneratorItem> items) { }

	private double CalculateDropChance(List<RuntimeGeneratorItem> items, RarityType rarity) { }

}

