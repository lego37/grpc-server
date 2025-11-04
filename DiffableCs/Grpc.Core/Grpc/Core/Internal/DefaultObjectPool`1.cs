namespace Grpc.Core.Internal;

internal class DefaultObjectPool : IObjectPool<T>, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public int threadLocalCapacity; //Field offset: 0x0

		public <>c__DisplayClass9_0() { }

		internal ThreadLocalData<T> <.ctor>b__0() { }

	}

	private class ThreadLocalData
	{
		[CompilerGenerated]
		private readonly Queue<T> <Queue>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private int <CreateBudget>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private int <DisposeBudget>k__BackingField; //Field offset: 0x0

		public int CreateBudget
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int DisposeBudget
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Queue<T> Queue
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public ThreadLocalData(int capacity) { }

		[CompilerGenerated]
		public int get_CreateBudget() { }

		[CompilerGenerated]
		public int get_DisposeBudget() { }

		[CompilerGenerated]
		public Queue<T> get_Queue() { }

		[CompilerGenerated]
		public void set_CreateBudget(int value) { }

		[CompilerGenerated]
		public void set_DisposeBudget(int value) { }

	}

	private readonly object myLock; //Field offset: 0x0
	private readonly Action<T> returnAction; //Field offset: 0x0
	private readonly Func<T> itemFactory; //Field offset: 0x0
	private readonly Queue<T> sharedQueue; //Field offset: 0x0
	private readonly int sharedCapacity; //Field offset: 0x0
	private readonly ThreadLocal<ThreadLocalData<T>> threadLocalData; //Field offset: 0x0
	private readonly int threadLocalCapacity; //Field offset: 0x0
	private readonly int rentLimit; //Field offset: 0x0
	private bool disposed; //Field offset: 0x0

	public DefaultObjectPool`1(Func<T> itemFactory, int sharedCapacity, int threadLocalCapacity) { }

	public override void Dispose() { }

	public override T Lease() { }

	private T LeaseInternal() { }

	public override void Return(T item) { }

}

