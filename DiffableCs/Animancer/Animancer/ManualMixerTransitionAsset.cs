namespace Animancer;

[CreateAssetMenu(menuName = "Animancer/Mixer Transition/Manual", order = 412)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/ManualMixerTransitionAsset")]
public class ManualMixerTransitionAsset : AnimancerTransitionAsset<ManualMixerTransition>
{
	internal class UnShared : UnShared<ManualMixerTransitionAsset, ManualMixerTransition, ManualMixerState>, ITransition, ITransition<ManualMixerState>, ITransition, IHasKey, IPolymorphic
	{

		public UnShared() { }

	}


	public ManualMixerTransitionAsset() { }

}

