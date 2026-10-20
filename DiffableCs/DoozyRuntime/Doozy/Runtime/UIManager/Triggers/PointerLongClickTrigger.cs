namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/PointerLongClick")]
public class PointerLongClickTrigger : SignalProvider, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
{
	[CompilerGenerated]
	private sealed class <Run>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PointerLongClickTrigger <>4__this; //Field offset: 0x20
		public PointerEventData eventData; //Field offset: 0x28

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
		public <Run>d__12(int <>1__state) { }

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

	public const float k_LongClickRegisterInterval = 0,5; //Field offset: 0x0
	public PointerEventDataEvent OnTrigger; //Field offset: 0x68
	private float m_LongClickTriggerTime; //Field offset: 0x70
	[CompilerGenerated]
	private Coroutine <run>k__BackingField; //Field offset: 0x78

	private Coroutine run
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public PointerLongClickTrigger() { }

	[CompilerGenerated]
	private Coroutine get_run() { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public void Reset() { }

	[IteratorStateMachine(typeof(<Run>d__12))]
	private IEnumerator Run(PointerEventData eventData) { }

	[CompilerGenerated]
	private void set_run(Coroutine value) { }

}

