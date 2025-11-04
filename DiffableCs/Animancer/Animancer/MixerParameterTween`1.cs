namespace Animancer;

public abstract class MixerParameterTween : Key, IUpdatable, IListItem
{
	[CompilerGenerated]
	private MixerState<TParameter> <Mixer>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private TParameter <StartValue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private TParameter <EndValue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private float <Duration>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private float <Time>k__BackingField; //Field offset: 0x0

	public float Duration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public TParameter EndValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public bool IsActive
	{
		 get { } //Length: 26
	}

	public MixerState<TParameter> Mixer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public float Progress
	{
		 get { } //Length: 11
		 set { } //Length: 11
	}

	public TParameter StartValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float Time
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public MixerParameterTween`1(MixerState<TParameter> mixer) { }

	public MixerParameterTween`1() { }

	private override void Animancer.IUpdatable.Update() { }

	protected abstract TParameter CalculateCurrentValue() { }

	[CompilerGenerated]
	public float get_Duration() { }

	[CompilerGenerated]
	public TParameter get_EndValue() { }

	public bool get_IsActive() { }

	[CompilerGenerated]
	public MixerState<TParameter> get_Mixer() { }

	public float get_Progress() { }

	[CompilerGenerated]
	public TParameter get_StartValue() { }

	[CompilerGenerated]
	public float get_Time() { }

	[CompilerGenerated]
	public void set_Duration(float value) { }

	[CompilerGenerated]
	public void set_EndValue(TParameter value) { }

	[CompilerGenerated]
	public void set_Mixer(MixerState<TParameter> value) { }

	public void set_Progress(float value) { }

	[CompilerGenerated]
	public void set_StartValue(TParameter value) { }

	[CompilerGenerated]
	public void set_Time(float value) { }

	public void Start(TParameter endValue, float duration) { }

	public void Stop() { }

}

