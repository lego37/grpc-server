namespace Steamworks;

public class SteamInventory : SteamSharedClass<SteamInventory>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<SteamInventoryFullUpdate_t> <>9__3_0; //Field offset: 0x8
		public static Action<SteamInventoryDefinitionUpdate_t> <>9__3_1; //Field offset: 0x10
		public static Func<InventoryDefId, InventoryDef> <>9__19_0; //Field offset: 0x18
		public static Func<InventoryDefId, InventoryDef> <>9__29_0; //Field offset: 0x20
		public static Func<InventoryItem, InventoryItemId> <>9__33_0; //Field offset: 0x28
		public static Func<InventoryItem, UInt32> <>9__33_1; //Field offset: 0x30
		public static Func<Amount, InventoryItemId> <>9__34_0; //Field offset: 0x38
		public static Func<Amount, UInt32> <>9__34_1; //Field offset: 0x40
		public static Func<InventoryDef, InventoryDefId> <>9__39_0; //Field offset: 0x48
		public static Func<IGrouping`2<InventoryDefId, InventoryDef>, InventoryDefId> <>9__39_1; //Field offset: 0x50
		public static Func<IGrouping`2<InventoryDefId, InventoryDef>, UInt32> <>9__39_2; //Field offset: 0x58

		private static <>c() { }

		public <>c() { }

		internal InventoryItemId <CraftItemAsync>b__33_0(InventoryItem x) { }

		internal uint <CraftItemAsync>b__33_1(InventoryItem x) { }

		internal InventoryItemId <CraftItemAsync>b__34_0(Amount x) { }

		internal uint <CraftItemAsync>b__34_1(Amount x) { }

		internal InventoryDef <GetDefinitions>b__29_0(InventoryDefId x) { }

		internal InventoryDef <GetDefinitionsWithPricesAsync>b__19_0(InventoryDefId x) { }

		internal void <InstallEvents>b__3_0(SteamInventoryFullUpdate_t x) { }

		internal void <InstallEvents>b__3_1(SteamInventoryDefinitionUpdate_t x) { }

		internal InventoryDefId <StartPurchaseAsync>b__39_0(InventoryDef x) { }

		internal InventoryDefId <StartPurchaseAsync>b__39_1(IGrouping<InventoryDefId, InventoryDef> x) { }

		internal uint <StartPurchaseAsync>b__39_2(IGrouping<InventoryDefId, InventoryDef> x) { }

	}

	[CompilerGenerated]
	private struct <AddPromoItemAsync>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		public InventoryDefId id; //Field offset: 0x20
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CraftItemAsync>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		public InventoryDef target; //Field offset: 0x20
		public InventoryItem[] list; //Field offset: 0x28
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CraftItemAsync>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		public InventoryDef target; //Field offset: 0x20
		public Amount[] list; //Field offset: 0x28
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeserializeAsync>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		public Byte[] data; //Field offset: 0x20
		public int dataLength; //Field offset: 0x28
		private IntPtr <ptr>5__2; //Field offset: 0x30
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GenerateItemAsync>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		public InventoryDef target; //Field offset: 0x20
		public int amount; //Field offset: 0x28
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetAllItemsAsync>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetDefinitionsWithPricesAsync>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<InventoryDef[]> <>t__builder; //Field offset: 0x8
		private CallResult<SteamInventoryRequestPricesResult_t> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GrantPromoItemsAsync>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartPurchaseAsync>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryPurchaseResult>> <>t__builder; //Field offset: 0x8
		public InventoryDef[] items; //Field offset: 0x20
		private CallResult<SteamInventoryStartPurchaseResult_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TriggerItemDropAsync>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		public InventoryDefId id; //Field offset: 0x20
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForDefinitions>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public float timeoutSeconds; //Field offset: 0x20
		private Stopwatch <sw>5__2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static Action<InventoryResult> OnInventoryUpdated; //Field offset: 0x0
	[CompilerGenerated]
	private static Action OnDefinitionsUpdated; //Field offset: 0x8
	[CompilerGenerated]
	private static string <Currency>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static InventoryItem[] <Items>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static InventoryDef[] <Definitions>k__BackingField; //Field offset: 0x20
	private static Dictionary<Int32, InventoryDef> _defMap; //Field offset: 0x28

	public static event Action OnDefinitionsUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 266
		[CompilerGenerated]
		 remove { } //Length: 266
	}

	public static event Action<InventoryResult> OnInventoryUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 391
		[CompilerGenerated]
		 remove { } //Length: 391
	}

	public internal static string Currency
	{
		[CompilerGenerated]
		 get { } //Length: 60
		[CompilerGenerated]
		internal set { } //Length: 151
	}

	public internal static InventoryDef[] Definitions
	{
		[CompilerGenerated]
		 get { } //Length: 60
		[CompilerGenerated]
		internal set { } //Length: 151
	}

	internal static ISteamInventory Internal
	{
		internal get { } //Length: 149
	}

	public internal static InventoryItem[] Items
	{
		[CompilerGenerated]
		 get { } //Length: 60
		[CompilerGenerated]
		internal set { } //Length: 151
	}

	public SteamInventory() { }

	[CompilerGenerated]
	public static void add_OnDefinitionsUpdated(Action value) { }

	[CompilerGenerated]
	public static void add_OnInventoryUpdated(Action<InventoryResult> value) { }

	[AsyncStateMachine(typeof(<AddPromoItemAsync>d__38))]
	public static Task<Nullable`1<InventoryResult>> AddPromoItemAsync(InventoryDefId id) { }

	[AsyncStateMachine(typeof(<CraftItemAsync>d__34))]
	public static Task<Nullable`1<InventoryResult>> CraftItemAsync(Amount[] list, InventoryDef target) { }

	[AsyncStateMachine(typeof(<CraftItemAsync>d__33))]
	public static Task<Nullable`1<InventoryResult>> CraftItemAsync(InventoryItem[] list, InventoryDef target) { }

	[AsyncStateMachine(typeof(<DeserializeAsync>d__35))]
	public static Task<Nullable`1<InventoryResult>> DeserializeAsync(Byte[] data, int dataLength = -1) { }

	public static InventoryDef FindDefinition(InventoryDefId defId) { }

	[AsyncStateMachine(typeof(<GenerateItemAsync>d__32))]
	public static Task<Nullable`1<InventoryResult>> GenerateItemAsync(InventoryDef target, int amount) { }

	[CompilerGenerated]
	public static string get_Currency() { }

	[CompilerGenerated]
	public static InventoryDef[] get_Definitions() { }

	internal static ISteamInventory get_Internal() { }

	[CompilerGenerated]
	public static InventoryItem[] get_Items() { }

	public static bool GetAllItems() { }

	[AsyncStateMachine(typeof(<GetAllItemsAsync>d__31))]
	public static Task<Nullable`1<InventoryResult>> GetAllItemsAsync() { }

	internal static InventoryDef[] GetDefinitions() { }

	[AsyncStateMachine(typeof(<GetDefinitionsWithPricesAsync>d__19))]
	public static Task<InventoryDef[]> GetDefinitionsWithPricesAsync() { }

	[AsyncStateMachine(typeof(<GrantPromoItemsAsync>d__36))]
	public static Task<Nullable`1<InventoryResult>> GrantPromoItemsAsync() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents(bool server) { }

	private static void InventoryUpdated(SteamInventoryFullUpdate_t x) { }

	private static void LoadDefinitions() { }

	public static void LoadItemDefinitions() { }

	[CompilerGenerated]
	public static void remove_OnDefinitionsUpdated(Action value) { }

	[CompilerGenerated]
	public static void remove_OnInventoryUpdated(Action<InventoryResult> value) { }

	[CompilerGenerated]
	internal static void set_Currency(string value) { }

	[CompilerGenerated]
	internal static void set_Definitions(InventoryDef[] value) { }

	[CompilerGenerated]
	internal static void set_Items(InventoryItem[] value) { }

	[AsyncStateMachine(typeof(<StartPurchaseAsync>d__39))]
	public static Task<Nullable`1<InventoryPurchaseResult>> StartPurchaseAsync(InventoryDef[] items) { }

	[AsyncStateMachine(typeof(<TriggerItemDropAsync>d__37))]
	public static Task<Nullable`1<InventoryResult>> TriggerItemDropAsync(InventoryDefId id) { }

	[AsyncStateMachine(typeof(<WaitForDefinitions>d__13))]
	public static Task<Boolean> WaitForDefinitions(float timeoutSeconds = 30) { }

}

