namespace Uncapped;

public class AnimationTriggerEventHandle : IEventHandle, IDisposable
{
	public AnimationTriggerEventConfig Config; //Field offset: 0x10
	private AnimationEventPostUpdater _animationEventUpdater; //Field offset: 0x18
	protected AnimancerComponent _animancerComponent; //Field offset: 0x20
	private ClipTransition _refClipTransition; //Field offset: 0x28
	private bool _isRunning; //Field offset: 0x30

	public AnimationTriggerEventHandle() { }

	public override void Dispose() { }

	private override void Uncapped.IEventHandle.EndAndRelease(EventContext eventContext) { }

	private override bool Uncapped.IEventHandle.IsDone(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.OwnerTransfer(EventContext newOwnerContext) { }

	private override bool Uncapped.IEventHandle.RepresentativeOnly() { }

	private override void Uncapped.IEventHandle.Start(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.Update(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.UpdateInterrupted(EventContext eventContext) { }

}

