namespace Uncapped.Collections;

public class RingBuffer : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ICollection
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__26 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public RingBuffer<T> <>4__this; //Field offset: 0x0
		private int <index>5__2; //Field offset: 0x0
		private int <i>5__3; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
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
		public <GetEnumerator>d__26(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	protected int _head; //Field offset: 0x0
	protected int _tail; //Field offset: 0x0
	private int _mostRecent; //Field offset: 0x0
	protected T[] _buffer; //Field offset: 0x0
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <WillOverwrite>k__BackingField; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 26
	}

	public override int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal T First
	{
		internal get { } //Length: 43
	}

	public override bool IsFull
	{
		 get { } //Length: 32
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	internal T Last
	{
		internal get { } //Length: 43
	}

	internal T Penultimate
	{
		internal get { } //Length: 62
	}

	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 3
	}

	private override object System.Collections.ICollection.SyncRoot
	{
		private get { } //Length: 4
	}

	public bool WillOverwrite
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RingBuffer`1(int capacity, bool overwrite) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public int get_Capacity() { }

	[CompilerGenerated]
	public override int get_Count() { }

	internal T get_First() { }

	public override bool get_IsFull() { }

	public bool get_IsReadOnly() { }

	internal T get_Last() { }

	internal T get_Penultimate() { }

	[CompilerGenerated]
	public bool get_WillOverwrite() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__26))]
	public IEnumerator<T> GetEnumerator() { }

	public T Peek() { }

	public T Pop() { }

	public override void Push(T item) { }

	[CompilerGenerated]
	protected void set_Count(int value) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGet(int index, out T item) { }

}

