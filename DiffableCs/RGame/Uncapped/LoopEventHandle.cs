namespace Uncapped;

public class LoopEventHandle : IEventHandle, IDisposable
{
	public StartStopLoopingEvent Config; //Field offset: 0x10
	private int _stage; //Field offset: 0x18
	private IEventRequirementMonitor _eventRequirement; //Field offset: 0x20

	public LoopEventHandle() { }

	public override void Dispose() { }

	internal bool IsDoneInternal(EventContext eventContext, IUnitLoopingEventData eventData) { }

	internal void Release(EventContext eventContext, IUnitLoopingEventData eventData) { }

	private void StartEventCompleteRunLoop(EventContext eventContext) { }

	internal void Trigger(EventContext eventContext, IUnitLoopingEventData eventData) { }

	private override void Uncapped.IEventHandle.EndAndRelease(EventContext eventContext) { }

	private override bool Uncapped.IEventHandle.IsDone(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.LateUpdate(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.OwnerTransfer(EventContext eventContext) { }

	private override bool Uncapped.IEventHandle.RepresentativeOnly() { }

	private override void Uncapped.IEventHandle.Start(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.UpdateInterrupted(EventContext eventContext) { }

}

