namespace Uncapped;

public class UnitPool : ManagedLifecyclePool<Unit>
{
	private EventTriggerRequirementCache[] _eventTriggerReqCaches; //Field offset: 0x78

	public UnitPool() { }

	public virtual void ReleaseAll() { }

	internal Unit TakeForSim(uint entityId, IReadOnlySimFrameComponentBuffers frameBuffers) { }

	internal Unit UIPresentationTake(IntKey<EventCollection>[] cosmeticEvents) { }

}

