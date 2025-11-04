namespace Uncapped;

public class ReleasePoolObjectTask : IScheduleTask
{
	[CompilerGenerated]
	private PoolObject<T> <PoolObject>k__BackingField; //Field offset: 0x0

	public PoolObject<T> PoolObject
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public ReleasePoolObjectTask`1() { }

	public static ReleasePoolObjectTask<T> CreateTask(PoolObject<T> poolObject) { }

	[CompilerGenerated]
	public PoolObject<T> get_PoolObject() { }

	[CompilerGenerated]
	public void set_PoolObject(PoolObject<T> value) { }

	private override void Uncapped.IScheduleTask.DoTask() { }

	private override void Uncapped.IScheduleTask.Reset() { }

}

