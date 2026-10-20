namespace Doozy.Runtime.Common;

public class SyncContext : SingletonBehaviour<SyncContext>
{
	[CompilerGenerated]
	private static TaskScheduler <unityTaskScheduler>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static int <unityThread>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static SynchronizationContext <unitySynchronizationContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly Queue<Action> <runInUpdate>k__BackingField; //Field offset: 0x18

	public static bool isOnUnityThread
	{
		 get { } //Length: 237
	}

	public static Queue<Action> runInUpdate
	{
		[CompilerGenerated]
		 get { } //Length: 84
	}

	public private static SynchronizationContext unitySynchronizationContext
	{
		[CompilerGenerated]
		 get { } //Length: 84
		[CompilerGenerated]
		private set { } //Length: 183
	}

	public private static TaskScheduler unityTaskScheduler
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 167
	}

	public private static int unityThread
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 88
	}

	private static SyncContext() { }

	public SyncContext() { }

	protected virtual void Awake() { }

	public static bool get_isOnUnityThread() { }

	[CompilerGenerated]
	public static Queue<Action> get_runInUpdate() { }

	[CompilerGenerated]
	public static SynchronizationContext get_unitySynchronizationContext() { }

	[CompilerGenerated]
	public static TaskScheduler get_unityTaskScheduler() { }

	[CompilerGenerated]
	public static int get_unityThread() { }

	public static void Initialize() { }

	public static void RunOnUnityThread(Action action) { }

	[CompilerGenerated]
	private static void set_unitySynchronizationContext(SynchronizationContext value) { }

	[CompilerGenerated]
	private static void set_unityTaskScheduler(TaskScheduler value) { }

	[CompilerGenerated]
	private static void set_unityThread(int value) { }

	private void Update() { }

}

