namespace Uncapped;

[DisallowMultipleComponent]
public class HealthTimeline : MonoBehaviour, IInjectEventOwner, IInjectGameDependencies, IInitializeHandler, IReleaseHandler
{
	public HealthPresentationLabelCondition[] Timeline; //Field offset: 0x20
	public IntKey<PresentationLabel> ImmunityLabel; //Field offset: 0x28
	public IntKey<PresentationLabel> HitLabel; //Field offset: 0x2C
	private IEventOwner _owner; //Field offset: 0x30
	private SignalRouter _router; //Field offset: 0x38

	public HealthTimeline() { }

	private override void Uncapped.IInjectEventOwner.Inject(IEventOwner eventOwner) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

