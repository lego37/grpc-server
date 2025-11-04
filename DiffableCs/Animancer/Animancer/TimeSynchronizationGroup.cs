namespace Animancer;

public class TimeSynchronizationGroup : HashSet<Object>
{
	private AnimancerComponent _Animancer; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<Single> <NormalizedTime>k__BackingField; //Field offset: 0x50

	public AnimancerComponent Animancer
	{
		 get { } //Length: 5
		 set { } //Length: 99
	}

	public Nullable<Single> NormalizedTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public TimeSynchronizationGroup(AnimancerComponent animancer) { }

	public AnimancerComponent get_Animancer() { }

	[CompilerGenerated]
	public Nullable<Single> get_NormalizedTime() { }

	public void set_Animancer(AnimancerComponent value) { }

	[CompilerGenerated]
	public void set_NormalizedTime(Nullable<Single> value) { }

	public bool StoreTime(object key) { }

	public bool StoreTime(object key, AnimancerState state) { }

	public bool SyncTime(object key) { }

	public bool SyncTime(object key, float deltaTime) { }

	public bool SyncTime(object key, AnimancerState state) { }

	public bool SyncTime(object key, AnimancerState state, float deltaTime) { }

}

