namespace Animancer;

public class CartesianMixerState : MixerState<Vector2>, ICopyable<CartesianMixerState>
{
	private Vector2[][] _BlendFactors; //Field offset: 0xB0
	private bool _BlendFactorsDirty; //Field offset: 0xB8

	protected virtual int ParameterCount
	{
		 get { } //Length: 6
	}

	public float ParameterX
	{
		 get { } //Length: 70
		 set { } //Length: 104
	}

	public float ParameterY
	{
		 get { } //Length: 70
		 set { } //Length: 101
	}

	public CartesianMixerState() { }

	private override void Animancer.ICopyable<Animancer.CartesianMixerState>.CopyFrom(CartesianMixerState copyFrom) { }

	public virtual void AppendParameter(StringBuilder text, Vector2 parameter) { }

	private void CalculateBlendFactors(int childCount) { }

	public virtual AnimancerState Clone(AnimancerPlayable root) { }

	protected virtual void ForceRecalculateWeights() { }

	protected virtual int get_ParameterCount() { }

	public float get_ParameterX() { }

	public float get_ParameterY() { }

	public virtual string GetParameterError(Vector2 value) { }

	protected virtual string GetParameterName(int index) { }

	protected virtual AnimatorControllerParameterType GetParameterType(int index) { }

	protected virtual object GetParameterValue(int index) { }

	public virtual void OnThresholdsChanged() { }

	public void set_ParameterX(float value) { }

	public void set_ParameterY(float value) { }

	protected virtual void SetParameterValue(int index, object value) { }

}

