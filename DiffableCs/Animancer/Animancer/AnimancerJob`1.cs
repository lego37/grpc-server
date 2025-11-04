namespace Animancer;

public abstract class AnimancerJob
{
	protected T _Job; //Field offset: 0x0
	protected AnimationScriptPlayable _Playable; //Field offset: 0x0

	protected AnimancerJob`1() { }

	protected void CreatePlayable(AnimancerPlayable animancer) { }

	public override void Destroy() { }

}

