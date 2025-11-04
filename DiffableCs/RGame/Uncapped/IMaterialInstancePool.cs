namespace Uncapped;

public interface IMaterialInstancePool
{

	public PoolObject<Material> Take(Material instance) { }

}

