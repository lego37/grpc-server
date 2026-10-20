namespace Uncapped;

public class UnitPoolManager : ManagedLifecyclePoolManager<Unit, IntKey`1<UnitType>, UnitPool>
{
	internal class UnitPoolAllocator : IPoolAllocator<UnitPool>
	{
		[CompilerGenerated]
		private IGameDependenciesProvider <Dependencies>k__BackingField; //Field offset: 0x10

		public IGameDependenciesProvider Dependencies
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public UnitPoolAllocator() { }

		[CompilerGenerated]
		public IGameDependenciesProvider get_Dependencies() { }

		[CompilerGenerated]
		public void set_Dependencies(IGameDependenciesProvider value) { }

		private override UnitPool Uncapped.IPoolAllocator<Uncapped.UnitPool>.Allocate(string poolName) { }

	}


	public UnitPoolManager() { }

	protected virtual UnitPool PoolByKey(IntKey<UnitType> unitType) { }

	public void Release(Unit unit) { }

	public Unit SimEntityTake(uint entityId, IReadOnlySimFrameComponentBuffers simFrameBuffers) { }

	public Unit UIPresentationTake(IntKey<UnitType> unitType, IntKey<EventCollection>[] cosmeticEvents) { }

}

