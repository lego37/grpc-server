namespace Uncapped;

public class SeasonRuntime
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<IntKey`1<CosmeticSlotLabel>, List`1<RuntimeGeneratorItem>>, ProbabilityItemModel> <>9__21_0; //Field offset: 0x8
		public static Func<IntKey`1<Entitlement>, Boolean> <>9__25_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal ProbabilityItemModel <CacheChestItemDropInfo>b__21_0(KeyValuePair<IntKey`1<CosmeticSlotLabel>, List`1<RuntimeGeneratorItem>> pair) { }

		internal bool <OwnedSeasonItemCount>b__25_0(IntKey<Entitlement> key) { }

	}

	private uint _seasonId; //Field offset: 0x10
	private DateTime _seasonEndDate; //Field offset: 0x18
	private BattlePassRuntime _battlePass; //Field offset: 0x20
	private MockSeasonChestData _mockSeasonChestData; //Field offset: 0x28
	private HashSet<IntKey`1<Entitlement>> _seasonItemsIntKey; //Field offset: 0x30
	private HashSet<IntKey`1<Entitlement>> _legendarySeasonItemsIntKey; //Field offset: 0x38
	private List<ProbabilityItemModel> _categorizedProbabilityItemCache; //Field offset: 0x40
	private List<ProbabilityItemModel> _categorizedLegendaryProbabilityItemCache; //Field offset: 0x48

	public BattlePassRuntime BattlePass
	{
		 get { } //Length: 5
	}

	public MockSeasonChestData MockSeasonChestData
	{
		 get { } //Length: 5
	}

	public DateTime SeasonEndDate
	{
		 get { } //Length: 5
	}

	public uint SeasonId
	{
		 get { } //Length: 112
	}

	public HashSet<IntKey`1<Entitlement>> SeasonItemsIntKey
	{
		 get { } //Length: 5
	}

	public SeasonRuntime() { }

	private void CacheChestItemDropInfo(IntKey<Entitlement> chestIntKey, out HashSet<IntKey`1<Entitlement>>& chestItems, out List<ProbabilityItemModel>& categorizedProbabilityItems) { }

	private void CategorizeChestCosmeticItems(RuntimeGeneratorItem item, Dictionary<IntKey`1<CosmeticSlotLabel>, List`1<RuntimeGeneratorItem>> categorizedItems) { }

	public void DebugClearProgression() { }

	public void FromProto(SeasonRuntimeState seasonRuntimeState, StatSourceCollections statSources, QuestManager questManager, StateUpdateSource source) { }

	public BattlePassRuntime get_BattlePass() { }

	public MockSeasonChestData get_MockSeasonChestData() { }

	public DateTime get_SeasonEndDate() { }

	public uint get_SeasonId() { }

	public HashSet<IntKey`1<Entitlement>> get_SeasonItemsIntKey() { }

	public List<ProbabilityItemModel> GetCachedCategorizedChestProbabilityItems(IntKey<Entitlement> chestEntitlement) { }

	public void Init(AccountService accountService) { }

	public void InitFromEditor(SeasonSource source) { }

	private void InitSeasonItems() { }

	public bool IsSeasonItem(IntKey<Entitlement> itemIntKey) { }

	public int OwnedSeasonItemCount() { }

	public int SeasonItemCount() { }

	public void UpdateState(PlayerSeasonalProgression seasonalProgression, QuestManager questManager, StateUpdateSource source) { }

}

