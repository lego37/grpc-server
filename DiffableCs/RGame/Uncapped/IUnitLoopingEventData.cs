namespace Uncapped;

public interface IUnitLoopingEventData : IUnitEventData, IEvent
{

	public IEventHandle CreateEventHandle(EventContext eventContext) { }

}

