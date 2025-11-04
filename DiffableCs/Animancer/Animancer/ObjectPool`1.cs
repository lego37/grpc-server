namespace Animancer;

public static class ObjectPool
{
	[IsReadOnly]
	internal struct Disposable : IDisposable
	{
		public readonly T Item; //Field offset: 0x0
		public readonly Action<T> OnRelease; //Field offset: 0x0

		public Disposable(out T item, Action<T> onRelease = null) { }

		private override void System.IDisposable.Dispose() { }

	}

	private static readonly List<T> Items; //Field offset: 0x0

	public static int Capacity
	{
		 get { } //Length: 189
		 set { } //Length: 653
	}

	public static int Count
	{
		 get { } //Length: 180
		 set { } //Length: 1125
	}

	private static ObjectPool`1() { }

	public static T Acquire() { }

	public static int get_Capacity() { }

	public static int get_Count() { }

	public static string GetDetails() { }

	public static void IncreaseCapacityTo(int capacity) { }

	public static void IncreaseCountTo(int count) { }

	public static void Release(T item) { }

	public static void set_Capacity(int value) { }

	public static void set_Count(int value) { }

}

