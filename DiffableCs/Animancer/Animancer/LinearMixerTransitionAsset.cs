namespace Animancer;

[CreateAssetMenu(menuName = "Animancer/Mixer Transition/Linear", order = 413)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/LinearMixerTransitionAsset")]
public class LinearMixerTransitionAsset : AnimancerTransitionAsset<LinearMixerTransition>
{
	internal class UnShared : UnShared<LinearMixerTransitionAsset, LinearMixerTransition, LinearMixerState>, ITransition, ITransition<LinearMixerState>, ITransition, IHasKey, IPolymorphic
	{

		public UnShared() { }

	}


	public LinearMixerTransitionAsset() { }

}

