namespace Uncapped;

public interface IAnimationSyncControl
{

	public void OnAnimationSyncEnd() { }

	public void OnAnimationSyncStart() { }

	public void OnAnimationSyncUpdate(float animationValue) { }

}

