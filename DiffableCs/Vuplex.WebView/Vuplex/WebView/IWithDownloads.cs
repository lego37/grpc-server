namespace Vuplex.WebView;

public interface IWithDownloads
{

	public event EventHandler<DownloadChangedEventArgs> DownloadProgressChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_DownloadProgressChanged(EventHandler<DownloadChangedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_DownloadProgressChanged(EventHandler<DownloadChangedEventArgs> value) { }

	public void SetDownloadsEnabled(bool enabled) { }

}

