namespace Uncapped;

[ExecuteAlways]
public class UnitAnimationComponent : CommonAnimationComponent, IInjectEventOwner
{
	private Unit _unit; //Field offset: 0x60
	private Action _cachedPostTransitionCallback; //Field offset: 0x68

	public UnitAnimationComponent() { }

	protected void Awake() { }

	private void EnsureCachedCallback() { }

	protected virtual bool HasPendingTransition(IEventRequirementMonitor eventRequirement) { }

	protected virtual void PerformLifetimeInitialization() { }

	private void PostTransition() { }

	protected virtual void QueueTransition(IEventRequirementMonitor eventRequirement) { }

	private override void Uncapped.IInjectEventOwner.Inject(IEventOwner eventOwner) { }

}

