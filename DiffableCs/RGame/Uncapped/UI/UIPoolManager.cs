namespace Uncapped.UI;

[CreateAssetMenu(fileName = "UIPoolManager", menuName = "Scriptable Objects/UIPoolManager", order = 1)]
public class UIPoolManager : ScriptableObject, IUIObjectPool
{
	private Dictionary<Type, IntKey`1<UIPrefabType>> _uiPrefabTypeCache; //Field offset: 0x18
	private Dictionary<IntKey`1<UIPrefabType>, UIObjectPool> _pools; //Field offset: 0x20
	private IGameDependenciesProvider _gameDeps; //Field offset: 0x28
	private IMenuDependenciesProvider _menuDeps; //Field offset: 0x30

	public UIPoolManager() { }

	public void CleanUp() { }

	public void CleanUpByKey(IntKey<UIPrefabType> key) { }

	private UIObjectPool GetPool() { }

	private UIObjectPool GetPool(Type type) { }

	private UIObjectPool GetPool(IntKey<UIPrefabType> prefabType) { }

	public void Init(IGameDependenciesProvider gameDeps, IMenuDependenciesProvider menuDeps) { }

	private UIObject Take(UIObjectPool pool, Transform parent) { }

	private override IntKey<UIPrefabType> Uncapped.UI.IUIObjectPool.GetPrefabKeyForType() { }

	private override void Uncapped.UI.IUIObjectPool.Release(UIObject uiObject) { }

	private override T Uncapped.UI.IUIObjectPool.Take(CanvasType layer) { }

	private override T Uncapped.UI.IUIObjectPool.Take(Transform parent) { }

	private override UIObject Uncapped.UI.IUIObjectPool.TakeByKey(IntKey<UIPrefabType> key, CanvasType layer) { }

	private override UIObject Uncapped.UI.IUIObjectPool.TakeByKey(IntKey<UIPrefabType> key, Transform parent) { }

}

