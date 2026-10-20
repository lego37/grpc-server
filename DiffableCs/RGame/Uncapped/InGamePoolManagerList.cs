namespace Uncapped;

public class InGamePoolManagerList : IVisualEffectPool, IMaterialInstancePool
{
	private PoolManager<VisualEffect, VisualEffectPool> _visualEffectPools; //Field offset: 0x10
	private PoolManager<Material, MaterialInstancePool> _materialInstancePools; //Field offset: 0x18

	public InGamePoolManagerList() { }

	public void Init() { }

	public void ReleaseAll() { }

	private override PoolObject<Material> Uncapped.IMaterialInstancePool.Take(Material instance) { }

	private override PoolObject<VisualEffect> Uncapped.IVisualEffectPool.Take(VisualEffect obj) { }

}

