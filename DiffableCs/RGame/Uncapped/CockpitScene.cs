namespace Uncapped;

public class CockpitScene : LifecycleManagedScene, IController<UICameraTargetControlContext>, IInjectMenuDependencies, ICreateHandler, IInitializeHandler, IReleaseHandler
{
	[SerializeField]
	private Camera _camera; //Field offset: 0x40
	[SerializeField]
	private Animator _cameraAnimator; //Field offset: 0x48
	[SerializeField]
	private AudioListenerController _audioListenerController; //Field offset: 0x50
	[SerializeField]
	private CockpitUIConfiguration[] _uiConfigurations; //Field offset: 0x58
	private AudioListenerControllable _audiolistenerControllable; //Field offset: 0x60
	private UICameraTargetControllable _uiCameraTargetControllable; //Field offset: 0x68
	private UICameraTargetControlContext _uiCameraTargetControlContext; //Field offset: 0x70

	private override UICameraTargetControlContext Uncapped.IController<Uncapped.UICameraTargetControlContext>.Context
	{
		private get { } //Length: 5
	}

	public CockpitScene() { }

	public IUIRoot FindRootForCanvasType(CanvasType canvasType) { }

	public void SetCameraLeftPosition() { }

	public void SetCameraMainPosition() { }

	public void SetCameraMovePosition(int movePosition) { }

	public void SetCameraRightPosition() { }

	private override void Uncapped.IController<Uncapped.UICameraTargetControlContext>.GainControl() { }

	private override UICameraTargetControlContext Uncapped.IController<Uncapped.UICameraTargetControlContext>.get_Context() { }

	private override void Uncapped.IController<Uncapped.UICameraTargetControlContext>.LoseControl() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

