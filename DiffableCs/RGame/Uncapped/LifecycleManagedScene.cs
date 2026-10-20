namespace Uncapped;

public abstract class LifecycleManagedScene : MonoBehaviour
{
	private IInitializeHandler[] _initializeHandlers; //Field offset: 0x20
	private IReleaseHandler[] _releaseHandlers; //Field offset: 0x28
	private IDestroyHandler[] _destroyHandlers; //Field offset: 0x30
	private Scene _scene; //Field offset: 0x38
	private bool _isShowing; //Field offset: 0x3C

	protected LifecycleManagedScene() { }

	public override void Hide() { }

	public void InjectAndCreate(Scene scene, IMenuDependenciesProvider menuDeps, IGameDependenciesProvider gameDeps) { }

	public override void Show() { }

}

