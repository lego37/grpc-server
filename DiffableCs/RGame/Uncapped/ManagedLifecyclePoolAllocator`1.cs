namespace Uncapped;

public class ManagedLifecyclePoolAllocator : IPoolAllocator<ManagedLifecyclePool`1<T>>
{
	[CompilerGenerated]
	private IGameDependenciesProvider <Dependencies>k__BackingField; //Field offset: 0x0

	public IGameDependenciesProvider Dependencies
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public ManagedLifecyclePoolAllocator`1() { }

	[CompilerGenerated]
	public IGameDependenciesProvider get_Dependencies() { }

	[CompilerGenerated]
	public void set_Dependencies(IGameDependenciesProvider value) { }

	private override ManagedLifecyclePool<T> Uncapped.IPoolAllocator<Uncapped.ManagedLifecyclePool<T>>.Allocate(string poolName) { }

}

