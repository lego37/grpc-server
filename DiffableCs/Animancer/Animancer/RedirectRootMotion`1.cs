namespace Animancer;

[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/RedirectRootMotion_1")]
[RequireComponent(typeof(Animator))]
public abstract class RedirectRootMotion : MonoBehaviour
{
	[SerializeField]
	[Tooltip("The Animator which provides the root motion")]
	private Animator _Animator; //Field offset: 0x0
	[SerializeField]
	[Tooltip("The object which the root motion will be applied to")]
	private T _Target; //Field offset: 0x0

	public Animator Animator
	{
		 get { } //Length: 5
	}

	public bool ApplyRootMotion
	{
		 get { } //Length: 305
	}

	public T Target
	{
		 get { } //Length: 5
	}

	protected RedirectRootMotion`1() { }

	public Animator get_Animator() { }

	public bool get_ApplyRootMotion() { }

	public T get_Target() { }

	protected abstract void OnAnimatorMove() { }

	protected override void OnValidate() { }

}

