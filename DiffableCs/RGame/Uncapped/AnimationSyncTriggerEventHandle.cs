namespace Uncapped;

public class AnimationSyncTriggerEventHandle : IEventHandle, IDisposable
{
	public AnimationSyncTriggerEventConfig Config; //Field offset: 0x10
	private AnimationSyncPostUpdater _animationSyncUpdater; //Field offset: 0x18
	private IAnimationSyncControl _syncTarget; //Field offset: 0x20
	private AnimancerComponent _animancerComponent; //Field offset: 0x28
	private NativeArray<Single> _animationBuffer; //Field offset: 0x30
	private ClipTransition _refClipTransition; //Field offset: 0x40
	private bool _isRunning; //Field offset: 0x48

	public AnimationSyncTriggerEventHandle() { }

	public override void Dispose() { }

	private void StopRunning() { }

	private override void Uncapped.IEventHandle.EndAndRelease(EventContext eventContext) { }

	private override bool Uncapped.IEventHandle.IsDone(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.OwnerTransfer(EventContext newOwnerContext) { }

	private override bool Uncapped.IEventHandle.RepresentativeOnly() { }

	private override void Uncapped.IEventHandle.Start(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.Update(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.UpdateInterrupted(EventContext eventContext) { }

}

