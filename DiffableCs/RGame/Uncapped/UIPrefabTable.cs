namespace Uncapped;

[CreateAssetMenu(fileName = "UIPrefabTable", menuName = "Scriptable Objects/Tables/UIPrefabTable", order = 1)]
public class UIPrefabTable : IntTable<UIPrefabType, UIPrefabTable>
{
	[CompilerGenerated]
	private struct <LoadUIPrefabAssetAsync>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public AssetReferenceGameObject prefabAsset; //Field offset: 0x20
		private TaskAwaiter<GameObject> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public UIPrefabTable() { }

	public static List<Task> DebugLoadAllUI() { }

	[AsyncStateMachine(typeof(<LoadUIPrefabAssetAsync>d__1))]
	private static Task LoadUIPrefabAssetAsync(AssetReferenceGameObject prefabAsset) { }

}

