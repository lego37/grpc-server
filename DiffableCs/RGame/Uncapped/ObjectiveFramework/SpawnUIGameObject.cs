namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class SpawnUIGameObject : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public SpawnUIGameObject <>4__this; //Field offset: 0x28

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
		public <Await>d__4(int <>1__state) { }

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

	public ValueInput GameObject; //Field offset: 0xA0
	public ValueInput FocusOn; //Field offset: 0xA8
	[DoNotSerialize]
	public ValueOutput Instance; //Field offset: 0xB0
	private GameObject _instance; //Field offset: 0xB8

	public SpawnUIGameObject() { }

	[IteratorStateMachine(typeof(<Await>d__4))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	private GameObject GetInstance(Flow flow) { }

}

