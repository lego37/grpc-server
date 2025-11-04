namespace Uncapped;

public class FixedRotationComponent : MonoBehaviour, IInjectGameDependencies, IInitializeHandler
{
	[HideInInspector]
	public Quaternion InitialLocalRotation; //Field offset: 0x20
	private SignalRouter _router; //Field offset: 0x30

	public FixedRotationComponent() { }

	protected void Awake() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

}

