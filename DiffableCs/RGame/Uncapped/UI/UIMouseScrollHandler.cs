namespace Uncapped.UI;

public class UIMouseScrollHandler : MonoBehaviour, IInitializeHandler, IReleaseHandler
{
	[CompilerGenerated]
	private sealed class <CheckScroll>d__5 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIMouseScrollHandler <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <CheckScroll>d__5(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public UnityEvent ScrollUp; //Field offset: 0x20
	public UnityEvent ScrollDown; //Field offset: 0x28
	private CoroutineHandle _coroutineHandle; //Field offset: 0x30

	public UIMouseScrollHandler() { }

	[IteratorStateMachine(typeof(<CheckScroll>d__5))]
	private IEnumerator<Single> CheckScroll() { }

	private void Scroll() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

