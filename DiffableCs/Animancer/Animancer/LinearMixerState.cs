namespace Animancer;

public class LinearMixerState : MixerState<Single>, ICopyable<LinearMixerState>
{
	internal interface ITransition : ITransition<LinearMixerState>, ITransition, IHasKey, IPolymorphic
	{

	}

	private bool _ExtrapolateSpeed; //Field offset: 0xB0

	public bool ExtrapolateSpeed
	{
		 get { } //Length: 8
		 set { } //Length: 288
	}

	protected virtual int ParameterCount
	{
		 get { } //Length: 6
	}

	public LinearMixerState() { }

	private override void Animancer.ICopyable<Animancer.LinearMixerState>.CopyFrom(LinearMixerState copyFrom) { }

	protected virtual void AppendDetails(StringBuilder text, string separator) { }

	public void AssertThresholdsSorted() { }

	public LinearMixerState AssignLinearThresholds(float min = 0, float max = 1) { }

	public virtual AnimancerState Clone(AnimancerPlayable root) { }

	protected virtual void ForceRecalculateWeights() { }

	public bool get_ExtrapolateSpeed() { }

	protected virtual int get_ParameterCount() { }

	public virtual string GetParameterError(float value) { }

	protected virtual string GetParameterName(int index) { }

	protected virtual AnimatorControllerParameterType GetParameterType(int index) { }

	protected virtual object GetParameterValue(int index) { }

	public void set_ExtrapolateSpeed(bool value) { }

	protected virtual void SetParameterValue(int index, object value) { }

}

