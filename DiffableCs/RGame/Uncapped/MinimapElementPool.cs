namespace Uncapped;

public class MinimapElementPool : Pool<MinimapElementComponent>
{

	public MinimapElementPool() { }

	protected virtual MinimapElementComponent CreatePooledItem() { }

	protected virtual void OnDestroyPoolObject(MinimapElementComponent obj) { }

	protected virtual void OnReleasedToPool(MinimapElementComponent obj) { }

	protected virtual void OnTakeFromPool(MinimapElementComponent obj) { }

}

