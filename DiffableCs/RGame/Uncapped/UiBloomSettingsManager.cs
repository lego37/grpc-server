namespace Uncapped;

[RequireComponent(typeof(HDCameraUI))]
public class UiBloomSettingsManager : MonoBehaviour, ICreateHandler, IInitializeHandler, IReleaseHandler
{
	private HDCameraUI _cameraUi; //Field offset: 0x20

	private Variable EnableUiBloom
	{
		private get { } //Length: 33
	}

	private IGraphicSettingsObserver VariableRegisterGraphics
	{
		private get { } //Length: 7
	}

	public UiBloomSettingsManager() { }

	public override void Create() { }

	private void EnableUiBloom_OnChanged(Variable obj) { }

	private Variable get_EnableUiBloom() { }

	private IGraphicSettingsObserver get_VariableRegisterGraphics() { }

	public override void Initialize() { }

	private void OnGraphicsQualityChanged(Variable graphicsQuality) { }

	public override void Release() { }

}

