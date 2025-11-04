namespace Uncapped;

public static class AsyncAssetTables
{
	[CompilerGenerated]
	private sealed class <>c__5
	{
		public static readonly <>c__5<TTable> <>9; //Field offset: 0x0
		public static Action<AsyncOperationHandle`1<TTable>> <>9__5_0; //Field offset: 0x0

		private static <>c__5`1() { }

		public <>c__5`1() { }

		internal void <LoadTableInBackground>b__5_0(AsyncOperationHandle<TTable> handle) { }

	}

	private static Dictionary<Type, Object> LoadingHandle; //Field offset: 0x0
	private static int LoadingCount; //Field offset: 0x8
	private static bool WantsToQuit; //Field offset: 0xC

	private static AsyncAssetTables() { }

	private static bool Application_wantsToQuit() { }

	public static void GetTable(Action<AsyncOperationHandle`1<TTable>> onComplete) { }

	public static float LoadProgress() { }

	public static void LoadTableInBackground(AssetReference assetRef) { }

	private static void Quit() { }

}

