namespace Steamworks;

public struct InventoryResult : IDisposable
{
	[CompilerGenerated]
	private struct <GetAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<InventoryResult>> <>t__builder; //Field offset: 0x8
		public SteamInventoryResult_t sresult; //Field offset: 0x20
		private Result <_result>5__2; //Field offset: 0x24
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal SteamInventoryResult_t _id; //Field offset: 0x0
	[CompilerGenerated]
	private bool <Expired>k__BackingField; //Field offset: 0x4

	public internal bool Expired
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public int ItemCount
	{
		 get { } //Length: 191
	}

	internal InventoryResult(SteamInventoryResult_t id, bool expired) { }

	public bool BelongsTo(SteamId steamId) { }

	public override void Dispose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_Expired() { }

	public int get_ItemCount() { }

	[AsyncStateMachine(typeof(<GetAsync>d__11))]
	internal static Task<Nullable`1<InventoryResult>> GetAsync(SteamInventoryResult_t sresult) { }

	public InventoryItem[] GetItems(bool includeProperties = false) { }

	public Byte[] Serialize() { }

	[CompilerGenerated]
	internal void set_Expired(bool value) { }

}

