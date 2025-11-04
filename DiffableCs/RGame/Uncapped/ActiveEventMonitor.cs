namespace Uncapped;

public struct ActiveEventMonitor
{
	public IEventRequirementMonitor Requirement; //Field offset: 0x0
	public Id EventHandleId; //Field offset: 0x8
	public IEvent EventData; //Field offset: 0x10

	public bool CheckRequirement(EventContext eventContext) { }

	public bool IsDone(EventContext eventContext) { }

}

