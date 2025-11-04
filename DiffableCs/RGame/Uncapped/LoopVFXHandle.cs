namespace Uncapped;

public class LoopVFXHandle : IEventHandle, IDisposable
{
	public VisualEffectEventConfig LoopVFXConfig; //Field offset: 0x10
	private List<Int32> _activeVisualEffects; //Field offset: 0x18
	private VisualEffectManager _depsVEM; //Field offset: 0x20

	public LoopVFXHandle() { }

	public override void Dispose() { }

	private void StopAndClearActiveVisualEffects() { }

	private override void Uncapped.IEventHandle.EndAndRelease(EventContext eventContext) { }

	private override bool Uncapped.IEventHandle.IsDone(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.OwnerTransfer(EventContext newOwnerContext) { }

	private override bool Uncapped.IEventHandle.RepresentativeOnly() { }

	private override void Uncapped.IEventHandle.Start(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.UpdateInterrupted(EventContext eventContext) { }

}

