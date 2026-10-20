namespace Doozy.Runtime.Reactor.Internal;

public sealed class ReactionCallback : MulticastDelegate
{

	public ReactionCallback`1(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(T value, AsyncCallback callback, object object) { }

	public override T EndInvoke(IAsyncResult result) { }

	public override T Invoke(T value) { }

}

