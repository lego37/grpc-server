namespace Animancer;

[CreateAssetMenu(menuName = "Animancer/Controller Transition/Base", order = 415)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/ControllerTransitionAsset")]
public class ControllerTransitionAsset : AnimancerTransitionAsset<ControllerTransition>
{
	internal class UnShared : UnShared<ControllerTransitionAsset, ControllerTransition, ControllerState>, ITransition, ITransition<ControllerState>, ITransition, IHasKey, IPolymorphic
	{

		public UnShared() { }

	}


	public ControllerTransitionAsset() { }

}

