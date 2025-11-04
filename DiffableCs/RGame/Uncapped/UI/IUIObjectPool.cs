namespace Uncapped.UI;

public interface IUIObjectPool
{

	public IntKey<UIPrefabType> GetPrefabKeyForType() { }

	public void Release(UIObject uiObject) { }

	public T Take(CanvasType canvasLayer = 0) { }

	public T Take(Transform parent) { }

	public UIObject TakeByKey(IntKey<UIPrefabType> key, Transform parent = null) { }

	public UIObject TakeByKey(IntKey<UIPrefabType> key, CanvasType canvasLayer = 0) { }

}

