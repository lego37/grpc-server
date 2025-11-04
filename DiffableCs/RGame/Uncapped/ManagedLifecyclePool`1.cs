namespace Uncapped;

[DebuggerDisplay("Pool: {DebugName}")]
public class ManagedLifecyclePool : Pool<T>
{
	internal class ComponentTracker
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<T> <>9; //Field offset: 0x0
			public static Func<Component, Boolean> <>9__3_0; //Field offset: 0x0
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"component", null}])]
			public static Func<Component, ValueTuple`2<Component, Boolean>> <>9__3_1; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal bool <SetEnabled>b__3_0(Component comp) { }

			internal ValueTuple<Component, Boolean> <SetEnabled>b__3_1(Component component) { }

		}

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"component", "startsOffEnabled"}])]
		private ValueTuple<Component, Boolean>[] _enableableComponents; //Field offset: 0x0
		private MeshLodComponent _lodComponent; //Field offset: 0x0

		public ComponentTracker() { }

		internal void FreezeLodLevel() { }

		internal void SetEnabled(GameObject obj, bool enable, int lodQuality) { }

		internal void UpdateLod(int lod) { }

	}

	[CompilerGenerated]
	private IGameDependenciesProvider <Dependencies>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <DebugName>k__BackingField; //Field offset: 0x0
	protected Dictionary<GameObject, List`1<IReleaseHandler>> _releaseHandlerMap; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"callback", "perpetuity"}])]
	protected Dictionary<GameObject, List`1<ValueTuple`2<Action`1<GameObject>, CallbackPerpetuity>>> _releaseCallbacksMap; //Field offset: 0x0
	protected Dictionary<GameObject, ComponentTracker<T>> _objectComponentMap; //Field offset: 0x0
	protected int _currentLod; //Field offset: 0x0

	public string DebugName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public IGameDependenciesProvider Dependencies
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public ManagedLifecyclePool`1() { }

	[CompilerGenerated]
	private void <Reserve>g__OnReserve|22_0(T obj) { }

	protected virtual T CreatePooledItem() { }

	protected void DetachParent(GameObject go) { }

	[CompilerGenerated]
	public string get_DebugName() { }

	[CompilerGenerated]
	public IGameDependenciesProvider get_Dependencies() { }

	public virtual void Init(int maxObjects = 2147483647, T poolType = null, int defaultCapacity = 2000, bool collectionCheck = false) { }

	protected virtual void OnDestroyPoolObject(T obj) { }

	private void OnLodChanged(Variable lodVariable) { }

	protected virtual void OnReleasedToPool(T obj) { }

	protected virtual void OnTakeFromPool(T obj) { }

	internal void RegisterReleaseCallback(PoolObject<GameObject> pooledObj, Action<GameObject> onReleaseFunction, CallbackPerpetuity callbackPerpetuity) { }

	public virtual void ReleaseAll() { }

	public void Reserve(int count) { }

	[CompilerGenerated]
	public void set_DebugName(string value) { }

	[CompilerGenerated]
	public void set_Dependencies(IGameDependenciesProvider value) { }

	protected override void SetGameObjectActive(T obj, bool enabled) { }

}

