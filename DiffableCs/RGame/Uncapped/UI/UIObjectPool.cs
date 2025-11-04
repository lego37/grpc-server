namespace Uncapped.UI;

public abstract class UIObjectPool
{
	private IMenuDependenciesProvider _menuDeps; //Field offset: 0x10
	private IGameDependenciesProvider _gameDeps; //Field offset: 0x18
	protected AssetReferenceGameObject _assetReference; //Field offset: 0x20
	private UIObject _prefab; //Field offset: 0x28
	protected IntKey<UIPrefabType> _prefabType; //Field offset: 0x30
	protected Transform _initializeToParent; //Field offset: 0x38
	private bool _hasJustCreatedPoolItem; //Field offset: 0x40

	protected UIObjectPool(IGameDependenciesProvider gameDeps, IMenuDependenciesProvider menuDeps, IntKey<UIPrefabType> prefabType) { }

	public abstract void CleanUp() { }

	protected UIObject CreatePooledItem() { }

	protected void OnDestroyPoolObject(UIObject obj) { }

	protected override void OnReturnedToPool(UIObject obj) { }

	protected override void OnTakeFromPool(UIObject obj) { }

	public abstract void Release(UIObject obj) { }

	public T Take(Transform parent) { }

	protected abstract UIObject Take() { }

}

