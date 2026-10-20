namespace Uncapped;

public static class SteamInventory
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__65_0; //Field offset: 0x8
		public static Action <>9__71_0; //Field offset: 0x10
		public static Action <>9__93_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <Debug_TryConsumeAll>b__65_0() { }

		internal void <SplitStacksIfNecessary>b__93_0() { }

		internal void <UpdateInventoryFromSteam>b__71_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass101_0
	{
		public SteamGeneratorContext context; //Field offset: 0x10
		public Action <>9__0; //Field offset: 0x18

		public <>c__DisplayClass101_0() { }

		internal void <FinalizeGeneratorContext>b__0() { }

	}

	[CompilerGenerated]
	private struct <Debug_PostDebugGiveAllAsync>d__90 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Task<Nullable`1<InventoryResult>> task; //Field offset: 0x28
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Debug_TryGenerateItemsAsync>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"itemDef", "amount"}])]
		public IList<ValueTuple`2<InventoryDef, UInt32>> items; //Field offset: 0x20
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"itemDef", "amount"}])]
		private IEnumerator<ValueTuple`2<InventoryDef, UInt32>> <>7__wrap1; //Field offset: 0x28
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PostConvertDuplicateToCurrencyAsync>d__91 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public object state; //Field offset: 0x28
		public Task<Nullable`1<InventoryResult>> task; //Field offset: 0x30
		private ExchangeResult <result>5__2; //Field offset: 0x38
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PostCraftItemsTaskAsync>d__58 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public object state; //Field offset: 0x28
		public Task<Nullable`1<InventoryResult>> task; //Field offset: 0x30
		private ExchangeResult <result>5__2; //Field offset: 0x38
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PostGeneratorTaskAsync>d__99 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public object state; //Field offset: 0x28
		public Task<Nullable`1<InventoryResult>> task; //Field offset: 0x30
		private SteamGeneratorContext <context>5__2; //Field offset: 0x38
		private int <rollAmount>5__3; //Field offset: 0x40
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PostInventoryTaskAsync>d__57 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Task<Nullable`1<InventoryResult>> task; //Field offset: 0x28
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PostPurchaseTaskAsync>d__73 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Task<Nullable`1<InventoryPurchaseResult>> task; //Field offset: 0x28
		private TaskAwaiter<Nullable`1<InventoryPurchaseResult>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal enum CraftItemStatus
	{
		OK = 0,
		TOO_MANY_ITEMS = 1,
		MISSING_DEFINITION = 2,
		NO_RECIPE_FOUND = 3,
		REQUIRED_ITEMS_NOT_FOUND = 4,
		UNIQUE_ITEM_ALREADY_PURCHASED = 5,
		PENDING_INVENTORY_ACTION_EXISTS = 6,
		FAILED = 7,
		NONE = 8,
	}

	internal enum PurchaseItemStatus
	{
		OK = 0,
		UNIQUE_ITEM_ALREADY_PURCHASED = 1,
		PENDING_INVENTORY_ACTION_EXISTS = 2,
		MISSING_DEFINITION = 3,
		NONE = 4,
	}

	public const int MaxCraftItemsPerCall = 50; //Field offset: 0x0
	public const int GeneratorPerRequestMax = 10000; //Field offset: 0x0
	public const int GeneratorPerSteamCallMax = 200; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <IsConnected>k__BackingField; //Field offset: 0x0
	public const int MaxInventoryUpdateFailedCount = 3; //Field offset: 0x0
	public const int AutoConsumeIfGeneratorCountAboveThis = 10; //Field offset: 0x0
	public const string ItemTypeBundle = "bundle"; //Field offset: 0x0
	public const string ItemTypeItem = "item"; //Field offset: 0x0
	public const double InventoryUpdateDelayPostMicroTranaction = 5; //Field offset: 0x0
	public const double IntervalRequestTime = 7,5; //Field offset: 0x0
	public const string ItemTypeGenerator = "generator"; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <HasReceivedFirstInventoryUpdate>k__BackingField; //Field offset: 0x1
	private static long OutstandingRequest; //Field offset: 0x8
	private static long ExpectedInventoryUpdate; //Field offset: 0x10
	private static long OustandingCallsInParallel; //Field offset: 0x18
	private static long InventoryUpdateRequestQueued; //Field offset: 0x20
	private static int InventoryUpdateFailedCount; //Field offset: 0x28
	private static Dictionary<IntKey`1<Entitlement>, List`1<EntitlementItem>> InventoryCache; //Field offset: 0x30
	private static HashSet<IntKey`1<Entitlement>> PendingInventoryCache; //Field offset: 0x38
	private static Dictionary<IntKey`1<Entitlement>, EntitlementConfig> EntitlementCache; //Field offset: 0x40
	private static DateTime TimeLastRequestedInventoryUpdate; //Field offset: 0x48
	private static SteamDuplicateToCurrencyResults LastDuplicateToCurrencyResults; //Field offset: 0x50
	private static SteamCraftItemsResults LastCraftResults; //Field offset: 0x58
	public static SignalRouter QueuedSignalRouter; //Field offset: 0x60
	private static ConcurrentQueue<Object> MessageQueue; //Field offset: 0x68
	private static readonly List<EntitlementItem> EmptyItemList; //Field offset: 0x70

	public private static bool HasReceivedFirstInventoryUpdate
	{
		[CompilerGenerated]
		 get { } //Length: 84
		[CompilerGenerated]
		private set { } //Length: 89
	}

	public private static bool IsConnected
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 88
	}

	private static SteamInventory() { }

	public static void AddEntitlementToPendingInventoryCache(IntKey<Entitlement> entitlementKey) { }

	public static bool AutoDuplicateProtectionEnabled() { }

	public static ExchangeResultsByInput[] BuildExchangeResultsByInput(ExchangeResultsContainer resultsContainer) { }

	private static void ConvertDuplicatesToCurrency(InventoryItem[] items, bool forceInventoryUpdate = false) { }

	public static CraftItemStatus CraftItems(IntKey<Entitlement> entitlementToCraft, IntKey<Entitlement> recipeMustRequireThisKey, uint instances) { }

	private static void CreateDuplicateCurrencySteamCallInternal(InventoryDef exchangeDef, InventoryItem item, int quantityToCraft, ref int numberOfCallsLeft) { }

	private static void Debug_FinalizeGiveAllItems() { }

	internal static bool Debug_GiveAllItems() { }

	[AsyncStateMachine(typeof(<Debug_PostDebugGiveAllAsync>d__90))]
	private static void Debug_PostDebugGiveAllAsync(Task<Nullable`1<InventoryResult>> task) { }

	internal static bool Debug_TryConsumeAll() { }

	internal static bool Debug_TryConsumeItem(InventoryItem item, uint amount) { }

	internal static bool Debug_TryGenerateItem(InventoryDef itemDef, uint amount) { }

	[AsyncStateMachine(typeof(<Debug_TryGenerateItemsAsync>d__63))]
	internal static Task<Boolean> Debug_TryGenerateItemsAsync(IList<ValueTuple`2<InventoryDef, UInt32>> items) { }

	private static long DecrementPendingCallsInParallel() { }

	private static void FinalizeConvertDuplicates(bool forceInventoryUpdate = false) { }

	private static void FinalizeGeneratorContext(SteamGeneratorContext context) { }

	private static void FinalizePostCraftItems() { }

	internal static bool FindItemsForRecipe(InventoryRecipe recipe, uint instances, out SteamCraftingContainer[] craftingContainers) { }

	private static bool FindItemsWithTag(string tag, out List<InventoryItem>& inventoryItems) { }

	public static void ForceRefresh(bool includeDefinitions, double forcedDelayTimeSeconds = 0) { }

	[CompilerGenerated]
	public static bool get_HasReceivedFirstInventoryUpdate() { }

	[CompilerGenerated]
	public static bool get_IsConnected() { }

	private static List<EntitlementItem> GetAllItemsBelongingToEntitlement(IntKey<Entitlement> entitlementKey) { }

	private static InventoryItem[] GetAllSteamworksInventoryItems() { }

	private static bool GetAnyPendingCallsInParallel() { }

	private static bool GetExpectingInventoryUpdate() { }

	private static bool GetInventoryUpdateRequestQueued() { }

	public static int GetItemCountForInstance(IntKey<Entitlement> entitlementKey, ulong itemIdInstance) { }

	private static int GetItemCountForInstance(InventoryItemId itemIdInstance) { }

	private static bool GetOutStandingRequestInFlight() { }

	private static RarityExchangeItemDefId GetRarityExchangeForItem(InventoryDef itemDef) { }

	internal static List<InventoryRecipe> GetRecipesForExchange(string exchange) { }

	public static int GetTotalItemCount(IntKey<Entitlement> entitlementKey) { }

	private static void IncrementPendingCallsInParallel() { }

	public static void Init() { }

	private static void InventoryVerifiedDifferent() { }

	public static bool IsEntitlementVisible(IntKey<Entitlement> entitlementKey) { }

	public static bool IsOwned(IntKey<Entitlement> entitlementKey) { }

	public static bool IsPendingInventoryRequest() { }

	private static void OnGameRichPresenceJoinRequested(Friend friend, string connectString) { }

	private static void OnSteamDefinitionsUpdated() { }

	private static void OnSteamException(Exception ex) { }

	private static void OnSteamInventoryUpdated(InventoryResult _) { }

	private static void OnSteamMicroTxnAuthorizationResponse(AppId appId, ulong orderId, bool wasAuthorized) { }

	private static void OnSteamServersConnected() { }

	private static void OnSteamServersDisconnected() { }

	[AsyncStateMachine(typeof(<PostConvertDuplicateToCurrencyAsync>d__91))]
	private static void PostConvertDuplicateToCurrencyAsync(Task<Nullable`1<InventoryResult>> task, object state) { }

	[AsyncStateMachine(typeof(<PostCraftItemsTaskAsync>d__58))]
	private static void PostCraftItemsTaskAsync(Task<Nullable`1<InventoryResult>> task, object state) { }

	[AsyncStateMachine(typeof(<PostGeneratorTaskAsync>d__99))]
	private static void PostGeneratorTaskAsync(Task<Nullable`1<InventoryResult>> task, object state) { }

	[AsyncStateMachine(typeof(<PostInventoryTaskAsync>d__57))]
	private static void PostInventoryTaskAsync(Task<Nullable`1<InventoryResult>> task) { }

	[AsyncStateMachine(typeof(<PostPurchaseTaskAsync>d__73))]
	public static void PostPurchaseTaskAsync(Task<Nullable`1<InventoryPurchaseResult>> task) { }

	private static void Quit() { }

	private static void Reset() { }

	public static void RunCallbacks() { }

	public static void RunSteamGenerator(SteamGeneratorContext incomingContext) { }

	[CompilerGenerated]
	private static void set_HasReceivedFirstInventoryUpdate(bool value) { }

	[CompilerGenerated]
	private static void set_IsConnected(bool value) { }

	private static void SetPendingCallsInParallel(long numberOfCalls) { }

	private static void SplitStacksIfNecessary() { }

	public static PurchaseItemStatus StartPurchase(IntKey<Entitlement> entitlement, uint amount) { }

	public static bool TryGetEntitlementConfig(IntKey<Entitlement> entitlementKey, out EntitlementConfig entitlementConfig) { }

	private static bool TryGetSteamDefinition(IntKey<Entitlement> entitlementKey, out InventoryDef steamDefinition) { }

	private static bool TryInventoryUpdate() { }

	private static bool TryLockRequest() { }

	private static void UnlockRequest() { }

	public static void UpdateCBTFlagOnEntitlementConfig(IntKey<Entitlement>[] cbtOnlyEntitlements) { }

	private static void UpdateInventoryCache() { }

	private static void UpdateInventoryFromSteam(bool expectInventoryToBeDifferent, double forcedDelayTimeSeconds = 0) { }

	private static void UpdateInventoryFromSteamInternal() { }

	private static void UpdatePendingInventoryCache(InventoryItem[] pendingItems, List<ExchangeResult> results) { }

	private static bool ValidateInventoryChanged() { }

}

