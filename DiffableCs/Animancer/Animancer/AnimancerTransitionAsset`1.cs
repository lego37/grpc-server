namespace Animancer;

[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/AnimancerTransitionAsset_1")]
public class AnimancerTransitionAsset : AnimancerTransitionAssetBase
{
	[SerializeReference]
	private TTransition _Transition; //Field offset: 0x0

	public bool HasTransition
	{
		 get { } //Length: 9
	}

	public TTransition Transition
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public AnimancerTransitionAsset`1() { }

	[Conditional("UNITY_ASSERTIONS")]
	private void AssertTransition() { }

	public bool get_HasTransition() { }

	public TTransition get_Transition() { }

	public virtual ITransition GetTransition() { }

	public void set_Transition(TTransition value) { }

}

