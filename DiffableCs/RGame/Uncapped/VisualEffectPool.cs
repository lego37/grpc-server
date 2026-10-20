namespace Uncapped;

public class VisualEffectPool : Pool<VisualEffect>
{

	public VisualEffectPool() { }

	protected virtual VisualEffect CreatePooledItem() { }

	protected virtual void OnDestroyPoolObject(VisualEffect obj) { }

	protected virtual void OnReleasedToPool(VisualEffect obj) { }

	protected virtual void OnTakeFromPool(VisualEffect obj) { }

}

