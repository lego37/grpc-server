namespace Uncapped;

public abstract class UnitEventData : EventKey, IUnitEventData, IEvent
{
	[CompilerGenerated]
	private sealed class <EnumerateAll>d__6 : IEnumerable<IUnitEventData>, IEnumerable, IEnumerator<IUnitEventData>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IUnitEventData <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public UnitEventData <>4__this; //Field offset: 0x28
		private IEnumerator<IUnitEventData> <>7__wrap1; //Field offset: 0x30

		private override IUnitEventData System.Collections.Generic.IEnumerator<Uncapped.IUnitEventData>.Current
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
		public <EnumerateAll>d__6(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IUnitEventData> System.Collections.Generic.IEnumerable<Uncapped.IUnitEventData>.GetEnumerator() { }

		[DebuggerHidden]
		private override IUnitEventData System.Collections.Generic.IEnumerator<Uncapped.IUnitEventData>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <RecursivelyEnumerateChildren>d__7 : IEnumerable<IUnitEventData>, IEnumerable, IEnumerator<IUnitEventData>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IUnitEventData <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20

		private override IUnitEventData System.Collections.Generic.IEnumerator<Uncapped.IUnitEventData>.Current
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
		public <RecursivelyEnumerateChildren>d__7(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IUnitEventData> System.Collections.Generic.IEnumerable<Uncapped.IUnitEventData>.GetEnumerator() { }

		[DebuggerHidden]
		private override IUnitEventData System.Collections.Generic.IEnumerator<Uncapped.IUnitEventData>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	public override bool IsValid
	{
		 get { } //Length: 3
	}

	protected UnitEventData() { }

	[IteratorStateMachine(typeof(<EnumerateAll>d__6))]
	public override IEnumerable<IUnitEventData> EnumerateAll() { }

	public override bool get_IsValid() { }

	public override void GetAll(List<TUnitEventData> output) { }

	public override bool HasProperty() { }

	[IteratorStateMachine(typeof(<RecursivelyEnumerateChildren>d__7))]
	protected override IEnumerable<IUnitEventData> RecursivelyEnumerateChildren() { }

	protected override void RecursivelyGetAllForChildren(List<TUnitEventData> output) { }

	protected override bool RecursivelyTryFindFirstInChildren(out TUnitEventData found, Predicate<TUnitEventData> predicate = null) { }

	public abstract void Trigger(EventContext eventContext) { }

	public override bool TryGetFirst(out TUnitEventData found, Predicate<TUnitEventData> predicate = null) { }

}

