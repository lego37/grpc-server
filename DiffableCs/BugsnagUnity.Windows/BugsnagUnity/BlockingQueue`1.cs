namespace BugsnagUnity;

internal class BlockingQueue
{
	[CompilerGenerated]
	private readonly Queue<T> <Queue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly object <QueueLock>k__BackingField; //Field offset: 0x0

	private Queue<T> Queue
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private object QueueLock
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	internal BlockingQueue`1() { }

	internal T Dequeue() { }

	internal void Enqueue(T item) { }

	[CompilerGenerated]
	private Queue<T> get_Queue() { }

	[CompilerGenerated]
	private object get_QueueLock() { }

}

