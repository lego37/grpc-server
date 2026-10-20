namespace Uncapped;

public class AudioLoopHandle : IEventHandle, IDisposable
{
	public AudioEventConfig Config; //Field offset: 0x10
	private PlaybackContextHandle _playback; //Field offset: 0x18

	public AudioLoopHandle() { }

	public override void Dispose() { }

	private override void Uncapped.IEventHandle.EndAndRelease(EventContext eventContext) { }

	private override bool Uncapped.IEventHandle.IsDone(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.OwnerTransfer(EventContext eventContext) { }

	private override bool Uncapped.IEventHandle.RepresentativeOnly() { }

	private override void Uncapped.IEventHandle.Start(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.UpdateInterrupted(EventContext eventContext) { }

}

