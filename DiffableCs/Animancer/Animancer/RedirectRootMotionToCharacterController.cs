namespace Animancer;

[AddComponentMenu("Animancer/Redirect Root Motion To Character Controller")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/RedirectRootMotionToCharacterController")]
public class RedirectRootMotionToCharacterController : RedirectRootMotion<CharacterController>
{

	public RedirectRootMotionToCharacterController() { }

	protected virtual void OnAnimatorMove() { }

}

