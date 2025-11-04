namespace Uncapped.UI;

public class UINotificationTimer
{
	[CompilerGenerated]
	private sealed class <TimerUpdate>d__5 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UINotificationTimer <>4__this; //Field offset: 0x18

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
		public <TimerUpdate>d__5(int <>1__state) { }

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

	private float _startTime; //Field offset: 0x10
	private float _lastUpdateTime; //Field offset: 0x14
	private Action<Single, Boolean> _updateCallback; //Field offset: 0x18
	private float _duration; //Field offset: 0x20
	private float _updateInterval; //Field offset: 0x24
	private bool _expired; //Field offset: 0x28
	private CoroutineHandle _timerUpdateHandle; //Field offset: 0x2C

	public bool Expired
	{
		 get { } //Length: 5
	}

	public UINotificationTimer() { }

	public UINotificationTimer(float duration, float interval, Action<Single, Boolean> callback) { }

	public bool get_Expired() { }

	public void Init(float duration, float interval, Action<Single, Boolean> callBack) { }

	public void Stop() { }

	[IteratorStateMachine(typeof(<TimerUpdate>d__5))]
	protected IEnumerator<Single> TimerUpdate() { }

}

