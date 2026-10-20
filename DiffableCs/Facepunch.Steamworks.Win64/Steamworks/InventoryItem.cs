namespace Steamworks;

public struct InventoryItem : IEquatable<InventoryItem>
{
	[CompilerGenerated]
	private struct <AddAsync>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		public InventoryItem add; //Field offset: 0x20
		public int quantity; //Field offset: 0x40
		public InventoryItem <>4__this; //Field offset: 0x48
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ConsumeAsync>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		public InventoryItem <>4__this; //Field offset: 0x20
		public int amount; //Field offset: 0x40
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SplitStackAsync>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		public InventoryItem <>4__this; //Field offset: 0x20
		public int quantity; //Field offset: 0x40
		private TaskAwaiter<Nullable`1<InventoryResult>> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal struct Amount
	{
		public InventoryItem Item; //Field offset: 0x0
		public int Quantity; //Field offset: 0x20

	}

	internal InventoryItemId _id; //Field offset: 0x0
	internal InventoryDefId _def; //Field offset: 0x8
	internal SteamItemFlags _flags; //Field offset: 0xC
	internal ushort _quantity; //Field offset: 0x10
	internal Dictionary<String, String> _properties; //Field offset: 0x18

	public DateTime Acquired
	{
		 get { } //Length: 570
	}

	public InventoryDef Def
	{
		 get { } //Length: 10
	}

	public InventoryDefId DefId
	{
		 get { } //Length: 4
	}

	public InventoryItemId Id
	{
		 get { } //Length: 4
	}

	public bool IsConsumed
	{
		 get { } //Length: 9
	}

	public bool IsNoTrade
	{
		 get { } //Length: 7
	}

	public bool IsRemoved
	{
		 get { } //Length: 9
	}

	public string Origin
	{
		 get { } //Length: 141
	}

	public Dictionary<String, String> Properties
	{
		 get { } //Length: 5
	}

	public int Quantity
	{
		 get { } //Length: 5
	}

	[AsyncStateMachine(typeof(<AddAsync>d__23))]
	public Task<Nullable`1<InventoryResult>> AddAsync(InventoryItem add, int quantity = 1) { }

	[AsyncStateMachine(typeof(<ConsumeAsync>d__21))]
	public Task<Nullable`1<InventoryResult>> ConsumeAsync(int amount = 1) { }

	public override bool Equals(InventoryItem p) { }

	public virtual bool Equals(object p) { }

	internal static InventoryItem From(SteamItemDetails_t details) { }

	public DateTime get_Acquired() { }

	public InventoryDef get_Def() { }

	public InventoryDefId get_DefId() { }

	public InventoryItemId get_Id() { }

	public bool get_IsConsumed() { }

	public bool get_IsNoTrade() { }

	public bool get_IsRemoved() { }

	public string get_Origin() { }

	public Dictionary<String, String> get_Properties() { }

	public int get_Quantity() { }

	public virtual int GetHashCode() { }

	internal static Dictionary<String, String> GetProperties(SteamInventoryResult_t result, int index) { }

	public static bool op_Equality(InventoryItem a, InventoryItem b) { }

	public static bool op_Inequality(InventoryItem a, InventoryItem b) { }

	[AsyncStateMachine(typeof(<SplitStackAsync>d__22))]
	public Task<Nullable`1<InventoryResult>> SplitStackAsync(int quantity = 1) { }

}

