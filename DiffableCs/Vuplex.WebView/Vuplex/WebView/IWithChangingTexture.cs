namespace Vuplex.WebView;

public interface IWithChangingTexture
{

	public event EventHandler<EventArgs`1<Texture2D>> TextureChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_TextureChanged(EventHandler<EventArgs`1<Texture2D>> value) { }

	[CompilerGenerated]
	public void remove_TextureChanged(EventHandler<EventArgs`1<Texture2D>> value) { }

}

