namespace Uncapped.UnityEngineExtensions;

public static class MECHelperExtension
{
	[CompilerGenerated]
	private sealed class <WaitingTimeoutAction>d__0 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public float timeOutTime; //Field offset: 0x18
		public Action<String> timeoutAction; //Field offset: 0x20
		public string reason; //Field offset: 0x28
		public Func<Boolean> condition; //Field offset: 0x30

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
		public <WaitingTimeoutAction>d__0(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <WaitingTimeoutAction>d__1 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public float timeOutTime; //Field offset: 0x18
		public Action timeoutAction; //Field offset: 0x20
		public Func<Boolean> condition; //Field offset: 0x28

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
		public <WaitingTimeoutAction>d__1(int <>1__state) { }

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


	[IteratorStateMachine(typeof(<WaitingTimeoutAction>d__0))]
	public static IEnumerator<Single> WaitingTimeoutAction(Func<Boolean> condition, float timeOutTime, Action<String> timeoutAction, string reason) { }

	[IteratorStateMachine(typeof(<WaitingTimeoutAction>d__1))]
	public static IEnumerator<Single> WaitingTimeoutAction(Func<Boolean> condition, float timeOutTime, Action timeoutAction) { }

}

