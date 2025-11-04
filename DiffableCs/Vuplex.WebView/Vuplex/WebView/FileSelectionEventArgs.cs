namespace Vuplex.WebView;

public class FileSelectionEventArgs : EventArgs
{
	public readonly String[] AcceptFilters; //Field offset: 0x10
	public readonly bool MultipleAllowed; //Field offset: 0x18
	public readonly Action<String[]> Continue; //Field offset: 0x20
	public readonly Action Cancel; //Field offset: 0x28

	public FileSelectionEventArgs(String[] acceptFilters, bool multipleAllowed, Action<String[]> continueCallback, Action cancelCallback) { }

}

