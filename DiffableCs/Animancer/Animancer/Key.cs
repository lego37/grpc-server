namespace Animancer;

public class Key : IListItem
{
	internal interface IListItem
	{

		public Key Key
		{
			 get { } //Length: 0
		}

		public Key get_Key() { }

	}

	[DefaultMember("Item")]
	internal class KeyedList : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ICollection
	{
		private const string SingleUse = "Each item can only be used in one KeyedList at a time."; //Field offset: 0x0
		private const string NotFound = "The specified item does not exist in this KeyedList."; //Field offset: 0x0
		private readonly List<T> Items; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 35
			 set { } //Length: 42
		}

		public override int Count
		{
			 get { } //Length: 26
		}

		public override T Item
		{
			 get { } //Length: 64
			 set { } //Length: 312
		}

		private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
		{
			private get { } //Length: 3
		}

		private override bool System.Collections.ICollection.IsSynchronized
		{
			private get { } //Length: 78
		}

		private override object System.Collections.ICollection.SyncRoot
		{
			private get { } //Length: 78
		}

		public KeyedList`1() { }

		public KeyedList`1(int capacity) { }

		public override void Add(T item) { }

		public void AddNew(T item) { }

		public override void Clear() { }

		public override bool Contains(T item) { }

		public override void CopyTo(T[] array, int index) { }

		public int get_Capacity() { }

		public override int get_Count() { }

		public override T get_Item(int index) { }

		public Enumerator<T> GetEnumerator() { }

		public override int IndexOf(T item) { }

		public override void Insert(int index, T item) { }

		public override bool Remove(T item) { }

		public override void RemoveAt(int index) { }

		public void RemoveAtSwap(int index) { }

		public bool RemoveSwap(T item) { }

		public void set_Capacity(int value) { }

		public override void set_Item(int index, T value) { }

		private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		private override object System.Collections.ICollection.get_SyncRoot() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	public const int NotInList = -1; //Field offset: 0x0
	private int _Index; //Field offset: 0x10

	private override Key Animancer.Key.IListItem.Key
	{
		private get { } //Length: 4
	}

	public Key() { }

	private override Key Animancer.Key.IListItem.get_Key() { }

	public static int IndexOf(Key key) { }

	public static bool IsInList(Key key) { }

}

