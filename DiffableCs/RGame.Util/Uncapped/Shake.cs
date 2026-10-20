namespace Uncapped;

public class Shake : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <ProcessUpdate>d__6 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public Shake <>4__this; //Field offset: 0x18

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
		public <ProcessUpdate>d__6(int <>1__state) { }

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

	private float _currShakeDuration; //Field offset: 0x20
	private float _currShakeAmount; //Field offset: 0x24
	private float _decreaseFactor; //Field offset: 0x28
	private Nullable<Vector3> _originalPos; //Field offset: 0x2C
	private CoroutineHandle _processUpdate; //Field offset: 0x3C

	public Shake() { }

	[IteratorStateMachine(typeof(<ProcessUpdate>d__6))]
	private IEnumerator<Single> ProcessUpdate() { }

	public void StartToShake(float shakeDuration, float shakeAmount, float decreaseFactor) { }

}

