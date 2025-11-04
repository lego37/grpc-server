namespace Uncapped.UI.Doozy.Runtime.Bindy;

[Tooltip("Represents a one-to-many data binding whereby we have one data source (sender) and one or more targets (receivers)")]
public class Binding
{
	[CompilerGenerated]
	private sealed class <get_SourceAndTargetBindables>d__10 : IEnumerable<Bindable>, IEnumerable, IEnumerator<Bindable>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Bindable <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Binding <>4__this; //Field offset: 0x28
		private Enumerator<Bindable> <>7__wrap1; //Field offset: 0x30

		private override Bindable System.Collections.Generic.IEnumerator<Doozy.Runtime.Bindy.Bindable>.Current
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
		public <get_SourceAndTargetBindables>d__10(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Bindable> System.Collections.Generic.IEnumerable<Doozy.Runtime.Bindy.Bindable>.GetEnumerator() { }

		[DebuggerHidden]
		private override Bindable System.Collections.Generic.IEnumerator<Doozy.Runtime.Bindy.Bindable>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private Bindable _source; //Field offset: 0x10
	[SerializeField]
	private List<Bindable> _targets; //Field offset: 0x18
	private Bind _bind; //Field offset: 0x20

	public Bindable Source
	{
		 get { } //Length: 5
	}

	private IEnumerable<Bindable> SourceAndTargetBindables
	{
		[IteratorStateMachine(typeof(<get_SourceAndTargetBindables>d__10))]
		private get { } //Length: 175
	}

	public IList<Bindable> Targets
	{
		 get { } //Length: 5
	}

	private Binding() { }

	public void Create() { }

	public static Binding CreateNewBinding() { }

	public Bindable get_Source() { }

	[IteratorStateMachine(typeof(<get_SourceAndTargetBindables>d__10))]
	private IEnumerable<Bindable> get_SourceAndTargetBindables() { }

	public IList<Bindable> get_Targets() { }

	public void Initialize() { }

	public void InjectContext(GameObject gameObject) { }

	public bool IsValid(ref string errorMsg) { }

	public void Release() { }

}

