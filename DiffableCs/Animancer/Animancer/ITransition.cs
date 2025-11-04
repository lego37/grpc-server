namespace Animancer;

public interface ITransition : IHasKey, IPolymorphic
{

	public float FadeDuration
	{
		 get { } //Length: 0
	}

	public FadeMode FadeMode
	{
		 get { } //Length: 0
	}

	public void Apply(AnimancerState state) { }

	public AnimancerState CreateState() { }

	public float get_FadeDuration() { }

	public FadeMode get_FadeMode() { }

}

