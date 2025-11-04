namespace Doozy.Runtime.Reactor.Internal;

public sealed class ReactionLoopCallback : MulticastDelegate
{

	public ReactionLoopCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(Reaction triggeringReaction, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(Reaction triggeringReaction) { }

}

