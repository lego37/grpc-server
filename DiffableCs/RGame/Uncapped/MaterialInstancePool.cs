namespace Uncapped;

public class MaterialInstancePool : Pool<Material>
{

	public MaterialInstancePool() { }

	protected virtual Material CreatePooledItem() { }

	protected virtual void OnDestroyPoolObject(Material instance) { }

	protected virtual void OnReleasedToPool(Material instance) { }

	protected virtual void OnTakeFromPool(Material instance) { }

}

