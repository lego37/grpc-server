namespace Uncapped;

public class ActivationComponent : MonoBehaviour, IInjectEventOwner, IInjectGameDependencies, IInitializeHandler, IReleaseHandler
{
	public bool HasActivationBar; //Field offset: 0x20
	public UnitProgressBarConfig ProgressBarConfig; //Field offset: 0x28
	private IEventOwner _eventOwner; //Field offset: 0x30
	private StaticGameData _staticGameData; //Field offset: 0x38

	public ActivationComponent() { }

	private override void Uncapped.IInjectEventOwner.Inject(IEventOwner eventOwner) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

