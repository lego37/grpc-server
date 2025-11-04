namespace Animancer;

[AddComponentMenu("Animancer/Redirect Root Motion To Rigidbody")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/RedirectRootMotionToRigidbody")]
public class RedirectRootMotionToRigidbody : RedirectRootMotion<Rigidbody>
{

	public RedirectRootMotionToRigidbody() { }

	protected virtual void OnAnimatorMove() { }

}

