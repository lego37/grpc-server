namespace Vuplex.WebView;

public interface IWithPopups
{

	public event EventHandler<PopupRequestedEventArgs> PopupRequested
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_PopupRequested(EventHandler<PopupRequestedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_PopupRequested(EventHandler<PopupRequestedEventArgs> value) { }

	public void SetPopupMode(PopupMode popupMode) { }

}

