namespace Uncapped;

public class ScreenManager : MonoBehaviour
{
	private static bool ShouldClearRenderBuffer; //Field offset: 0x0
	private int _currentScreenWidth; //Field offset: 0x20
	private int _currentScreenHeight; //Field offset: 0x24
	private FullScreenMode _currentFullscreenMode; //Field offset: 0x28
	[CompilerGenerated]
	private EventHandler<Vector2Int> ScreenSizeChangedEvent; //Field offset: 0x30
	[CompilerGenerated]
	private EventHandler<FullScreenMode> FullScreenModeChangedEvent; //Field offset: 0x38

	public event EventHandler<FullScreenMode> FullScreenModeChangedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event EventHandler<Vector2Int> ScreenSizeChangedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	private Variable Resolution
	{
		private get { } //Length: 33
	}

	private Variable UserFullScreenMode
	{
		private get { } //Length: 33
	}

	public ScreenManager() { }

	[CompilerGenerated]
	public void add_FullScreenModeChangedEvent(EventHandler<FullScreenMode> value) { }

	[CompilerGenerated]
	public void add_ScreenSizeChangedEvent(EventHandler<Vector2Int> value) { }

	public void ClearRenderBuffer() { }

	private Variable get_Resolution() { }

	private Variable get_UserFullScreenMode() { }

	public void Init() { }

	private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera) { }

	public void ProcessUpdate() { }

	[CompilerGenerated]
	public void remove_FullScreenModeChangedEvent(EventHandler<FullScreenMode> value) { }

	[CompilerGenerated]
	public void remove_ScreenSizeChangedEvent(EventHandler<Vector2Int> value) { }

}

