namespace Uncapped;

public class HealthComponent : MonoBehaviour, IInjectEventOwner, IInjectGameDependencies, IInitializeHandler, IReleaseHandler
{
	public UnitProgressBarConfig ProgressBarConfig; //Field offset: 0x20
	private IEventOwner _eventOwner; //Field offset: 0x28
	private SignalRouter _router; //Field offset: 0x30
	private StaticGameData _staticGameData; //Field offset: 0x38
	private ICrashReporter _crashReporter; //Field offset: 0x40

	public Color Color
	{
		 get { } //Length: 207
	}

	public HealthComponent() { }

	public Color get_Color() { }

	private override void Uncapped.IInjectEventOwner.Inject(IEventOwner eventOwner) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

