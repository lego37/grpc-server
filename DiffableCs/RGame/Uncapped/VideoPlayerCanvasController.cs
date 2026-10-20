namespace Uncapped;

public class VideoPlayerCanvasController : MonoBehaviour, IInjectGameDependencies, ICreateHandler, IDestroyHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public VideoPlayerCanvasController <>4__this; //Field offset: 0x10
		public float canvasWidth; //Field offset: 0x18
		public float canvasHeight; //Field offset: 0x1C

		public <>c__DisplayClass10_0() { }

		internal void <PlayCinematic>b__0(AsyncOperationHandle<GameObject> obj) { }

	}

	[SerializeField]
	private AssetReference _cinematicCanvasAsset; //Field offset: 0x20
	[SerializeField]
	private Camera _uiCamera; //Field offset: 0x28
	private IUIObjectPool _uiPool; //Field offset: 0x30
	private SignalRouter _signalRouter; //Field offset: 0x38
	private MusicManager _musicManager; //Field offset: 0x40
	private AsyncOperationHandle<GameObject> _cinematicHandle; //Field offset: 0x48
	private bool _isIntroLoaded; //Field offset: 0x68

	public VideoPlayerCanvasController() { }

	private void OnCinematicFinished(VideoPlayer player) { }

	private void OnCinematicSkipped(CinematicController controller) { }

	private void OnVideoReadyToPlay(VideoPlayer player) { }

	private void PlayCinematic(PlayCinematicSignal signal) { }

	private void ReleaseVideo() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IDestroyHandler.Destroy() { }

}

