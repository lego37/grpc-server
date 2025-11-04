namespace SpriteShadersUltimate.Demo;

public class Demo_Trigger : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <PlayEvent>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Demo_TriggerEvent demoEvent; //Field offset: 0x20
		public Demo_Trigger <>4__this; //Field offset: 0x28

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
		public <PlayEvent>d__6(int <>1__state) { }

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

	private ShaderFaderSSU fader; //Field offset: 0x20
	public List<Demo_TriggerEvent> events; //Field offset: 0x28

	public Demo_Trigger() { }

	public void ChangeState(bool isActive) { }

	private void OnTriggerEnter2D(Collider2D collision) { }

	private void OnTriggerExit2D(Collider2D collision) { }

	[IteratorStateMachine(typeof(<PlayEvent>d__6))]
	private IEnumerator PlayEvent(Demo_TriggerEvent demoEvent) { }

	private void Start() { }

}

