namespace Uncapped;

[RequireComponent(typeof(Unit))]
public class HeadQuarters : MonoBehaviour, IInjectEventOwner, IInjectGameDependencies, IInitializeHandler, IReleaseHandler
{
	public UnitProgressBarConfig ProgressBarConfig; //Field offset: 0x20
	private IEventOwner _eventOwner; //Field offset: 0x28
	private StaticGameData _staticGameData; //Field offset: 0x30

	public HeadQuarters() { }

	private override void Uncapped.IInjectEventOwner.Inject(IEventOwner eventOwner) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

