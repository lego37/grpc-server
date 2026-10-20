namespace Vuplex.WebView;

public interface IWithAuth
{

	public event EventHandler<AuthRequestedEventArgs> AuthRequested
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_AuthRequested(EventHandler<AuthRequestedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_AuthRequested(EventHandler<AuthRequestedEventArgs> value) { }

}

