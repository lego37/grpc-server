namespace Vuplex.WebView;

public interface IWithFallbackVideo
{

	public event EventHandler<EventArgs`1<Rect>> VideoRectChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool FallbackVideoEnabled
	{
		 get { } //Length: 0
	}

	public Texture2D VideoTexture
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_VideoRectChanged(EventHandler<EventArgs`1<Rect>> value) { }

	public Material CreateVideoMaterial() { }

	public bool get_FallbackVideoEnabled() { }

	public Texture2D get_VideoTexture() { }

	[CompilerGenerated]
	public void remove_VideoRectChanged(EventHandler<EventArgs`1<Rect>> value) { }

	public void SetFallbackVideoEnabled(bool enabled) { }

}

