namespace Vuplex.WebView.Internal;

internal class UrlChangedMessage : BridgeMessage
{
	public UrlAction urlAction; //Field offset: 0x18

	public UrlChangedMessage() { }

}

