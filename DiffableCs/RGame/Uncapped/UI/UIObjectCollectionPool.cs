namespace Uncapped.UI;

public class UIObjectCollectionPool : UIObjectPool
{
	protected IObjectPool<UIObject> _pool; //Field offset: 0x48
	private Dictionary<GameObject, UILifecycleOwner> _activeUILifecycleObjects; //Field offset: 0x50

	public UIObjectCollectionPool(IGameDependenciesProvider gameDeps, IMenuDependenciesProvider menuDeps, IntKey<UIPrefabType> prefabTypeKey) { }

	public virtual void CleanUp() { }

	protected virtual void OnReturnedToPool(UIObject obj) { }

	protected virtual void OnTakeFromPool(UIObject obj) { }

	public virtual void Release(UIObject obj) { }

	protected virtual UIObject Take() { }

}

