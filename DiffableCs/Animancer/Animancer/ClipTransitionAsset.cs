namespace Animancer;

[CreateAssetMenu(menuName = "Animancer/Clip Transition", order = 411)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/ClipTransitionAsset")]
public class ClipTransitionAsset : AnimancerTransitionAsset<ClipTransition>
{
	internal class UnShared : UnShared<ClipTransitionAsset, ClipTransition, ClipState>, ITransition, ITransition<ClipState>, ITransition, IHasKey, IPolymorphic
	{

		public UnShared() { }

	}


	public ClipTransitionAsset() { }

}

