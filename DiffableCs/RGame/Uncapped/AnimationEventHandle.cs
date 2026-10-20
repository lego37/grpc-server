namespace Uncapped;

public class AnimationEventHandle : IEventHandle, IDisposable
{
	public AnimationEventConfig Config; //Field offset: 0x10

	public AnimationEventHandle() { }

	public override void Dispose() { }

	private override void Uncapped.IEventHandle.EndAndRelease(EventContext eventContext) { }

	private override bool Uncapped.IEventHandle.IsDone(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.OwnerTransfer(EventContext newOwnerContext) { }

	private override bool Uncapped.IEventHandle.RepresentativeOnly() { }

	private override void Uncapped.IEventHandle.Start(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.UpdateInterrupted(EventContext eventContext) { }

}

