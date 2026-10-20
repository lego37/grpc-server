namespace Animancer;

public class DirectionalMixerState : MixerState<Vector2>, ICopyable<DirectionalMixerState>
{
	private const float AngleFactor = 2; //Field offset: 0x0
	private Single[] _ThresholdMagnitudes; //Field offset: 0xB0
	private Vector2[][] _BlendFactors; //Field offset: 0xB8
	private bool _BlendFactorsDirty; //Field offset: 0xC0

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

	public DirectionalMixerState() { }

	private override void Animancer.ICopyable<Animancer.DirectionalMixerState>.CopyFrom(DirectionalMixerState copyFrom) { }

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

	private static float SignedAngle(Vector2 a, Vector2 b) { }

}

