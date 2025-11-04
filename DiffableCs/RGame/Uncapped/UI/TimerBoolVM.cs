namespace Uncapped.UI;

public class TimerBoolVM : ViewModel
{
	[CompilerGenerated]
	private sealed class <<TriggerActivation>g__Complete|9_0>d : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public TimerBoolVM <>4__this; //Field offset: 0x18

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
		public <<TriggerActivation>g__Complete|9_0>d(int <>1__state) { }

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

	private bool _triedToStartBeforeInitialize; //Field offset: 0x50
	private CoroutineHandle _timerHandle; //Field offset: 0x54
	[Min(0)]
	[Tooltip("How long to show the effect (in seconds)")]
	public float SecondsToShow; //Field offset: 0x58
	private bool _isActiveValue; //Field offset: 0x5C

	public private bool IsActiveValue
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public TimerBoolVM() { }

	[CompilerGenerated]
	[IteratorStateMachine(typeof(<<TriggerActivation>g__Complete|9_0>d))]
	private IEnumerator<Single> <TriggerActivation>g__Complete|9_0() { }

	public bool get_IsActiveValue() { }

	public virtual void Initialize() { }

	private void KillTimer() { }

	public virtual void Release() { }

	private void set_IsActiveValue(bool value) { }

	public void TriggerActivation() { }

	public void TriggerCompletion() { }

}

