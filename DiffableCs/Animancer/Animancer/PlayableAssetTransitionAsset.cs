namespace Animancer;

[CreateAssetMenu(menuName = "Animancer/Playable Asset Transition", order = 419)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/PlayableAssetTransitionAsset")]
public class PlayableAssetTransitionAsset : AnimancerTransitionAsset<PlayableAssetTransition>
{
	internal class UnShared : UnShared<PlayableAssetTransitionAsset, PlayableAssetTransition, PlayableAssetState>, ITransition, ITransition<PlayableAssetState>, ITransition, IHasKey, IPolymorphic
	{

		public UnShared() { }

	}


	public PlayableAssetTransitionAsset() { }

}

