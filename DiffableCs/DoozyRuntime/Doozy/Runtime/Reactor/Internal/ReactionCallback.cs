namespace Doozy.Runtime.Reactor.Internal;

public sealed class ReactionCallback : MulticastDelegate
{

	public ReactionCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke() { }

}

