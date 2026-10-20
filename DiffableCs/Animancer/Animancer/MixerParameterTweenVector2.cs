namespace Animancer;

public class MixerParameterTweenVector2 : MixerParameterTween<Vector2>
{

	public MixerParameterTweenVector2() { }

	public MixerParameterTweenVector2(MixerState<Vector2> mixer) { }

	protected virtual Vector2 CalculateCurrentValue() { }

}

