namespace Uncapped.UI;

public class UIObjectModalPool : UIObjectPool
{
	protected UIObject _modalObject; //Field offset: 0x48

	public UIObjectModalPool(IGameDependenciesProvider gameDeps, IMenuDependenciesProvider menuDeps, IntKey<UIPrefabType> prefabType) { }

	public virtual void CleanUp() { }

	public virtual void Release(UIObject obj) { }

	protected virtual UIObject Take() { }

}

