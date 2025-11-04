namespace Uncapped;

public abstract class LoopEventData : UnitEventData, IUnitLoopingEventData, IUnitEventData, IEvent
{

	protected LoopEventData`1() { }

	public abstract IEventHandle CreateEventHandle(EventContext eventContext) { }

}

