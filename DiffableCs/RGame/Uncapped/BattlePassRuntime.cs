namespace Uncapped;

public class BattlePassRuntime : ProgressionRuntime
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ProgressionRewardItemRuntime, UInt64> <>9__35_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ulong <InterleaveFreeAndPaidRewardItems>b__35_0(ProgressionRewardItemRuntime model) { }

	}

	private AccountService _accountService; //Field offset: 0x78
	private ProgressionKey _freeBattlePassKey; //Field offset: 0x80
	private ProgressionKey _paidBattlePassKey; //Field offset: 0x88
	[CompilerGenerated]
	private uint <BattlePassId>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private IntKey<Entitlement> <BattlePassBundleKey>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private IntKey<Entitlement> <BattlePassEntitlementKey>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private EntitlementExchangeCost <EntitlementExchangeCost>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private uint <PricePerLevel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private SteamDigitalCurrencyType <LevelPurchaseCurrencyType>k__BackingField; //Field offset: 0xAC
	private CriterionStat _battlepassStat; //Field offset: 0xB0
	private List<ProgressionRewardItemRuntime> _freeRewardItems; //Field offset: 0xB8
	private List<ProgressionRewardItemRuntime> _paidRewardItems; //Field offset: 0xC0

	public private IntKey<Entitlement> BattlePassBundleKey
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private IntKey<Entitlement> BattlePassEntitlementKey
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private uint BattlePassId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private EntitlementExchangeCost EntitlementExchangeCost
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool IsActive
	{
		 get { } //Length: 69
	}

	public private SteamDigitalCurrencyType LevelPurchaseCurrencyType
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private uint PricePerLevel
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public BattlePassRuntime() { }

	public void DebugClearProgression() { }

	public void FromProto(SeasonRuntimeState seasonalProgression, StatSourceCollection statSourceCollection, StateUpdateSource source) { }

	[CompilerGenerated]
	public IntKey<Entitlement> get_BattlePassBundleKey() { }

	[CompilerGenerated]
	public IntKey<Entitlement> get_BattlePassEntitlementKey() { }

	[CompilerGenerated]
	public uint get_BattlePassId() { }

	[CompilerGenerated]
	public EntitlementExchangeCost get_EntitlementExchangeCost() { }

	public bool get_IsActive() { }

	[CompilerGenerated]
	public SteamDigitalCurrencyType get_LevelPurchaseCurrencyType() { }

	[CompilerGenerated]
	public uint get_PricePerLevel() { }

	public Reward GetNewlyGrantedAdditionalFreeReward(EndOfGameProgressionReward reward) { }

	public Reward GetNewlyGrantedAdditionalPaidReward(EndOfGameProgressionReward reward) { }

	public void Init(AccountService accountService) { }

	private void InterleaveFreeAndPaidRewardItems() { }

	public virtual bool IsSubscribed() { }

	[CompilerGenerated]
	private void set_BattlePassBundleKey(IntKey<Entitlement> value) { }

	[CompilerGenerated]
	private void set_BattlePassEntitlementKey(IntKey<Entitlement> value) { }

	[CompilerGenerated]
	private void set_BattlePassId(uint value) { }

	[CompilerGenerated]
	private void set_EntitlementExchangeCost(EntitlementExchangeCost value) { }

	[CompilerGenerated]
	private void set_LevelPurchaseCurrencyType(SteamDigitalCurrencyType value) { }

	[CompilerGenerated]
	private void set_PricePerLevel(uint value) { }

	public virtual uint SubscriptionPrice() { }

	private void UpdatePaidBattlepassPrice() { }

	public void UpdateState(PlayerSeasonalProgression seasonalProgression, StateUpdateSource source) { }

	public bool WereAdditionalRewardsGranted(List<EndOfGameProgressionReward> newRewards) { }

}

