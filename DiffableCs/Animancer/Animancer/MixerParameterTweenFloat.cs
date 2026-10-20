namespace Animancer;

public class MixerParameterTweenFloat : MixerParameterTween<Single>
{

	public MixerParameterTweenFloat() { }

	public MixerParameterTweenFloat(MixerState<Single> mixer) { }

	protected virtual float CalculateCurrentValue() { }

}

