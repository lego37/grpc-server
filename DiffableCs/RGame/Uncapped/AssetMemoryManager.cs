namespace Uncapped;

public class AssetMemoryManager : SimpleMonoBehaviourSingleton<AssetMemoryManager>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public LoadSceneMode loadSceneMode; //Field offset: 0x10
		public bool activateSceneOnLoad; //Field offset: 0x14

		public <>c__DisplayClass14_0() { }

		internal AsyncOperationHandle<SceneInstance> <LoadSceneAsset>g__SceneLoadFunc|0(AssetReference assetRef) { }

	}

	[CompilerGenerated]
	private sealed class <IsDoneInternal>d__12 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public AssetMemoryManager <>4__this; //Field offset: 0x18
		public uint bucket; //Field offset: 0x20
		public Action onComplete; //Field offset: 0x28

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <IsDoneInternal>d__12(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal class Bucket : IBucket
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<T> <>9; //Field offset: 0x0
			public static Func<AsyncOperationHandle`1<T>, Boolean> <>9__6_0; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal bool <Uncapped.AssetMemoryManager.IBucket.Done>b__6_0(AsyncOperationHandle<T> x) { }

		}

		private Dictionary<String, AsyncOperationHandle`1<T>> _assetMap; //Field offset: 0x0
		private bool _cachedResult; //Field offset: 0x0

		public Bucket`1() { }

		public void Add(AssetReference ar, AsyncOperationHandle<T> handle) { }

		public void Remove(AssetReference ar) { }

		public AsyncOperationHandle RemoveScene(AssetReference ar) { }

		public bool TryGetValue(AssetReference ar, out AsyncOperationHandle<T>& handle) { }

		private override bool Uncapped.AssetMemoryManager.IBucket.Done() { }

		private override void Uncapped.AssetMemoryManager.IBucket.Release() { }

	}

	internal interface IBucket
	{

		public bool Done() { }

		public void Release() { }

	}

	private Dictionary<UInt32, List`1<IBucket>> _assetMemoryMap; //Field offset: 0x20
	private Dictionary<UInt32, UInt32> _bucketLocks; //Field offset: 0x28

	public AssetMemoryManager() { }

	[CompilerGenerated]
	internal static AsyncOperationHandle<T> <LoadAsset>g__LoadFunc|13_0(AssetReference assetRef) { }

	public void AddManualBucketLock(uint bucket) { }

	public void CheckDone(uint bucket, Action onComplete) { }

	public void ForceClearAllManualLockingReferences(uint bucket) { }

	public AsyncOperationHandle<T> GetAssetHandle(AssetReference toLoad, uint bucket) { }

	public T GetLoadedAsset(AssetReference loadedAssetReference, uint bucket) { }

	public bool IsDone(uint bucket) { }

	[IteratorStateMachine(typeof(<IsDoneInternal>d__12))]
	private IEnumerator<Single> IsDoneInternal(uint bucket, Action onComplete) { }

	private bool IsManuallyLocked(uint bucket) { }

	public AsyncOperationHandle<T> LoadAsset(AssetReference toLoad, uint bucket, Action<AsyncOperationHandle`1<T>> onComplete) { }

	public AsyncOperationHandle<T> LoadAssetHelper(Func<AssetReference, AsyncOperationHandle`1<T>> loadFunction, AssetReference toLoad, uint bucket, Action<AsyncOperationHandle`1<T>> onComplete) { }

	public AsyncOperationHandle<SceneInstance> LoadSceneAsset(AssetReference toLoad, uint bucket, LoadSceneMode loadSceneMode, bool activateSceneOnLoad, Action<AsyncOperationHandle`1<SceneInstance>> onComplete) { }

	public void ReleaseBucket(uint bucket) { }

	public void RemoveManualBucketLock(uint bucket) { }

	public bool TryGetLoadedAsset(AssetReference toLoad, uint bucket, out T loadedAsset) { }

	public void UnloadAsset(AssetReference unload, uint bucket) { }

	public AsyncOperationHandle UnloadSceneAsset(AssetReference referance, uint bucket) { }

	public float WaitUntilDone(uint bucket) { }

}

