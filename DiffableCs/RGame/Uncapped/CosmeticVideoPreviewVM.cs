namespace Uncapped;

public class CosmeticVideoPreviewVM : ViewModel<CosmeticVideoPreviewModel>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public CosmeticVideoPreviewVM <>4__this; //Field offset: 0x10
		public CosmeticItemAssetReferenceVideo videoReference; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <RefreshViewModel>b__0(AsyncOperationHandle<VideoClip> handle) { }

	}

	private bool _pendingPlayRequested; //Field offset: 0x58
	[SerializeField]
	private VideoPlayer _videoPlayer; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoPlay>k__BackingField; //Field offset: 0x68
	private VideoClip _videoClip; //Field offset: 0x70
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x78
	private Cosmetics _cosmetics; //Field offset: 0x80
	private VideoClip _clipPlayingOnDisable; //Field offset: 0x88

	public private bool AutoPlay
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsVideoLoaded
	{
		 get { } //Length: 202
	}

	public VideoClip VideoClip
	{
		 get { } //Length: 5
		 set { } //Length: 207
	}

	public CosmeticVideoPreviewVM() { }

	public void Cleanup() { }

	[CompilerGenerated]
	public bool get_AutoPlay() { }

	public bool get_IsVideoLoaded() { }

	public VideoClip get_VideoClip() { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	public void Play() { }

	private void PlayVideo() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	[CompilerGenerated]
	private void set_AutoPlay(bool value) { }

	public void set_VideoClip(VideoClip value) { }

	private void StopPlayingVideo() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

