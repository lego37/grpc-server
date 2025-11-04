namespace Animancer;

public class TimeSynchronizer
{
	[CompilerGenerated]
	private T <CurrentGroup>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <SynchronizeDefaultGroup>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private double <NormalizedTime>k__BackingField; //Field offset: 0x0

	public T CurrentGroup
	{
		[CompilerGenerated]
		 get { } //Length: 161
		[CompilerGenerated]
		 set { } //Length: 181
	}

	public double NormalizedTime
	{
		[CompilerGenerated]
		 get { } //Length: 49
		[CompilerGenerated]
		 set { } //Length: 116
	}

	public bool SynchronizeDefaultGroup
	{
		[CompilerGenerated]
		 get { } //Length: 48
		[CompilerGenerated]
		 set { } //Length: 116
	}

	public TimeSynchronizer`1() { }

	public TimeSynchronizer`1(T group, bool synchronizeDefaultGroup = false) { }

	[CompilerGenerated]
	public T get_CurrentGroup() { }

	[CompilerGenerated]
	public double get_NormalizedTime() { }

	[CompilerGenerated]
	public bool get_SynchronizeDefaultGroup() { }

	[CompilerGenerated]
	public void set_CurrentGroup(T value) { }

	[CompilerGenerated]
	public void set_NormalizedTime(double value) { }

	[CompilerGenerated]
	public void set_SynchronizeDefaultGroup(bool value) { }

	public void StoreTime(AnimancerLayer layer) { }

	public void StoreTime(AnimancerState state) { }

	public bool SyncTime(AnimancerLayer layer, T group) { }

	public bool SyncTime(AnimancerLayer layer, T group, float deltaTime) { }

	public bool SyncTime(AnimancerState state, T group) { }

	public bool SyncTime(AnimancerState state, T group, float deltaTime) { }

}

