namespace Animancer;

[AddComponentMenu("Animancer/Redirect Root Motion To Transform")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/RedirectRootMotionToTransform")]
public class RedirectRootMotionToTransform : RedirectRootMotion<Transform>
{

	public RedirectRootMotionToTransform() { }

	protected virtual void OnAnimatorMove() { }

}

