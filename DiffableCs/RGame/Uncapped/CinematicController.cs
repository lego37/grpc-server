namespace Uncapped;

public class CinematicController : MonoBehaviour
{
	public VideoPlayer VideoPlayerRef; //Field offset: 0x20
	public UIView VideoView; //Field offset: 0x28
	public InputActionReference SkipVideoInputAction; //Field offset: 0x30
	public GameObject SkipVideoProgressor; //Field offset: 0x38
	private Progressor _progressor; //Field offset: 0x40
	public Action<CinematicController> OnVideoSkipped; //Field offset: 0x48
	private int _vSyncCount; //Field offset: 0x50

	public CinematicController() { }

	protected override void CinematicFinished(VideoPlayer _) { }

	private void DisableVSync() { }

	protected void EnableVSync() { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	private void OnSkipVideoCanceled(CallbackContext context) { }

	protected override void OnSkipVideoPerformed(CallbackContext context) { }

	private void OnSkipVideoStarted(CallbackContext context) { }

	public void PrepareVideoToCamera(Camera camera) { }

	private void RegisterSkipInputAction() { }

	private void UnregisterSkipInputAction() { }

}

