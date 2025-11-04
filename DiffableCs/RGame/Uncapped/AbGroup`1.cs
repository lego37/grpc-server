namespace Uncapped;

public abstract class AbGroup
{
	[CompilerGenerated]
	private sealed class <GetElements>d__26 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public AbGroup<T> <>4__this; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 41
		}

		[DebuggerHidden]
		public <GetElements>d__26(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[HideInInspector]
	[SerializeField]
	private T[] _elements; //Field offset: 0x0

	protected abstract int ABGroupCount
	{
		 get { } //Length: 0
	}

	public T[] Elements
	{
		 get { } //Length: 5
	}

	public T Slot0
	{
		 get { } //Length: 22
		 set { } //Length: 25
	}

	public T Slot1
	{
		 get { } //Length: 25
		 set { } //Length: 28
	}

	public T Slot2
	{
		 get { } //Length: 25
		 set { } //Length: 28
	}

	public T Slot3
	{
		 get { } //Length: 25
		 set { } //Length: 28
	}

	public T Slot4
	{
		 get { } //Length: 25
		 set { } //Length: 28
	}

	public T Slot5
	{
		 get { } //Length: 25
		 set { } //Length: 28
	}

	protected AbGroup`1() { }

	protected abstract int get_ABGroupCount() { }

	public T[] get_Elements() { }

	public T get_Slot0() { }

	public T get_Slot1() { }

	public T get_Slot2() { }

	public T get_Slot3() { }

	public T get_Slot4() { }

	public T get_Slot5() { }

	[IteratorStateMachine(typeof(<GetElements>d__26))]
	public IEnumerable<T> GetElements() { }

	protected T GetSlot(int index) { }

	protected void ResizeArrayIfNeccessary(int requestIndex) { }

	public void set_Slot0(T value) { }

	public void set_Slot1(T value) { }

	public void set_Slot2(T value) { }

	public void set_Slot3(T value) { }

	public void set_Slot4(T value) { }

	public void set_Slot5(T value) { }

	protected void SetSlot(int index, T quest) { }

}

