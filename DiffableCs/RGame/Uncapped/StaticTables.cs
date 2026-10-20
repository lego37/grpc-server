namespace Uncapped;

[Extension]
public static class StaticTables
{
	[CompilerGenerated]
	private struct <LoadTableAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public AssetReference assetRef; //Field offset: 0x0
		private AsyncOperationHandle<TTable> <tableHandle>5__2; //Field offset: 0x0
		private TaskAwaiter<TTable> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static Dictionary<Type, IIntTable> Tables; //Field offset: 0x0
	private static Dictionary<Type, Type> ElementTableRuntimeTypeCache; //Field offset: 0x8

	private static StaticTables() { }

	public static bool Contains(IntKey<TElement> key, Type tableType) { }

	[Extension]
	public static bool Exists(IntKey<TElement> key) { }

	[Extension]
	public static TElement GetElement(IntKey<TElement> key) { }

	public static TElement GetElementByID(uint id) { }

	public static TElement GetElementByID(uint id, Type tableType) { }

	public static Type GetElementTableType(Type elementType) { }

	public static TTable GetTable() { }

	public static IIntTable GetTable(Type tableType) { }

	[AsyncStateMachine(typeof(<LoadTableAsync>d__10`2))]
	public static Task LoadTableAsync(AssetReference assetRef) { }

}

