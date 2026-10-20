namespace Uncapped;

[RequireComponent(typeof(Camera))]
public class LockAspectRatioBehaviour : MonoBehaviour, IInjectMenuDependencies, IInitializeHandler, IReleaseHandler
{
	[SerializeField]
	private LockAspectRatioSettings _settings; //Field offset: 0x20
	private ScreenManager _screenManager; //Field offset: 0x28
	private Camera _camera; //Field offset: 0x30

	public LockAspectRatioBehaviour() { }

	private void OnScreenSizeChanged(object sender, Vector2Int e) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void UpdateCameraViewport(int width, int height) { }

}

