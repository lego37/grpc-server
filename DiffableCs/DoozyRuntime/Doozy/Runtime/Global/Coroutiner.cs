namespace Doozy.Runtime.Global;

public class Coroutiner : SingletonBehaviour<Coroutiner>
{
	[CompilerGenerated]
	private sealed class <DelayExecution>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public UnityAction callback; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <DelayExecution>d__12(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <DelayExecution>d__13 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int numberOfFrames; //Field offset: 0x20
		public UnityAction callback; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <DelayExecution>d__13(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <DelayExecution>d__14 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public int numberOfFrames; //Field offset: 0x18
		public Action<Boolean> callback; //Field offset: 0x20
		public bool triggerCallbacks; //Field offset: 0x28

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
		public <DelayExecution>d__14(int <>1__state) { }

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
	private sealed class <DelayExecutionToTheEndOfFrame>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UnityAction callback; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <DelayExecutionToTheEndOfFrame>d__15(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <DelayExecutionToTheNextFrame>d__16 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UnityAction callback; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <DelayExecutionToTheNextFrame>d__16(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	public Coroutiner() { }

	[IteratorStateMachine(typeof(<DelayExecution>d__14))]
	public static IEnumerator<Single> DelayExecution(Action<Boolean> callback, bool triggerCallbacks, int numberOfFrames) { }

	[IteratorStateMachine(typeof(<DelayExecution>d__13))]
	public static IEnumerator DelayExecution(UnityAction callback, int numberOfFrames) { }

	[IteratorStateMachine(typeof(<DelayExecution>d__12))]
	public static IEnumerator DelayExecution(UnityAction callback, float delay) { }

	[IteratorStateMachine(typeof(<DelayExecutionToTheEndOfFrame>d__15))]
	public static IEnumerator DelayExecutionToTheEndOfFrame(UnityAction callback) { }

	[IteratorStateMachine(typeof(<DelayExecutionToTheNextFrame>d__16))]
	public static IEnumerator DelayExecutionToTheNextFrame(UnityAction callback) { }

	public static Coroutine ExecuteAtEndOfFrame(UnityAction callback) { }

	public static Coroutine ExecuteLater(UnityAction callback, int numberOfFrames) { }

	public static Coroutine ExecuteLater(UnityAction callback, float delay) { }

	public static Coroutine ExecuteNextFrame(UnityAction callback) { }

	public static Coroutine Start(IEnumerator enumerator) { }

	public Coroutine StartLocalCoroutine(IEnumerator enumerator) { }

	public static void Stop(Coroutine coroutine) { }

	public static void Stop(IEnumerator enumerator) { }

	public static void StopAll() { }

	public void StopAllLocalCoroutines() { }

	public void StopLocalCoroutine(IEnumerator enumerator) { }

	public void StopLocalCoroutine(Coroutine coroutine) { }

}

