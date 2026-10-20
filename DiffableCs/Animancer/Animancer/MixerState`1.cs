namespace Animancer;

public abstract class MixerState : ManualMixerState, ICopyable<MixerState`1<TParameter>>
{
	private TParameter[] _Thresholds; //Field offset: 0x0
	private TParameter _Parameter; //Field offset: 0x0

	public bool HasThresholds
	{
		 get { } //Length: 54
	}

	public TParameter Parameter
	{
		 get { } //Length: 9
		 set { } //Length: 110
	}

	protected MixerState`1() { }

	public AnimancerState Add(object child, TParameter threshold) { }

	public AnimancerState Add(ITransition transition, TParameter threshold) { }

	public ClipState Add(AnimationClip clip, TParameter threshold) { }

	public void Add(AnimancerState state, TParameter threshold) { }

	private override void Animancer.ICopyable<Animancer.MixerState<TParameter>>.CopyFrom(MixerState<TParameter> copyFrom) { }

	protected virtual void AppendDetails(StringBuilder text, string separator) { }

	public override void AppendParameter(StringBuilder description, TParameter parameter) { }

	public void CalculateThresholds(Func<AnimancerState, TParameter> calculate) { }

	public bool get_HasThresholds() { }

	public TParameter get_Parameter() { }

	public virtual string GetDisplayKey(AnimancerState state) { }

	public abstract string GetParameterError(TParameter parameter) { }

	public TParameter GetThreshold(int index) { }

	protected virtual void OnChildCapacityChanged() { }

	public override void OnThresholdsChanged() { }

	public virtual void RecreatePlayable() { }

	public void set_Parameter(TParameter value) { }

	public void SetThreshold(int index, TParameter threshold) { }

	public void SetThresholds(TParameter[] thresholds) { }

	public bool ValidateThresholdCount() { }

}

