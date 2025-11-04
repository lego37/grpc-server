namespace Uncapped.UI;

public class UIObjectLocalPool
{
	private RectTransform _uiObjectParentContainer; //Field offset: 0x10
	private IUIObjectPool _centralPool; //Field offset: 0x18
	private Dictionary<IntKey`1<UIPrefabType>, UIObject> _localPool; //Field offset: 0x20

	public UIObjectLocalPool() { }

	public void Init(IUIObjectPool pool, RectTransform container) { }

	public void Release() { }

	public void ReleaseToLocalPool(IntKey<UIPrefabType> prefabKey) { }

	public UIObject TakeFromLocalPool(IntKey<UIPrefabType> prefabKey) { }

}

