namespace Vuplex.WebView;

public class ScriptDialogEventArgs : EventArgs
{
	public readonly string Message; //Field offset: 0x0
	public readonly Action<T> Continue; //Field offset: 0x0

	public ScriptDialogEventArgs`1(string message, Action<T> continueCallback) { }

}

