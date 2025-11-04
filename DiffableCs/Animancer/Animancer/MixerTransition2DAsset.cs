namespace Animancer;

[CreateAssetMenu(menuName = "Animancer/Mixer Transition/2D", order = 414)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/MixerTransition2DAsset")]
public class MixerTransition2DAsset : AnimancerTransitionAsset<MixerTransition2D>
{
	internal class UnShared : UnShared<MixerTransition2DAsset, MixerTransition2D, MixerState`1<Vector2>>, ITransition2D, ITransition<MixerState`1<Vector2>>, ITransition, IHasKey, IPolymorphic
	{

		public UnShared() { }

	}


	public MixerTransition2DAsset() { }

}

