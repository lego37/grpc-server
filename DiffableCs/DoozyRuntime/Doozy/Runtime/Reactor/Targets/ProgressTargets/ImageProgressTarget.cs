namespace Doozy.Runtime.Reactor.Targets.ProgressTargets;

[AddComponentMenu("Reactor/Targets/Image Progress Target")]
public class ImageProgressTarget : MetaProgressTarget<Image>
{

	public ImageProgressTarget() { }

	public virtual void UpdateTarget(ProgressorGroup progressorGroup) { }

	public virtual void UpdateTarget(Progressor progressor) { }

}

