namespace Vuplex.WebView.Internal;

internal class WindowsWebPluginRegistrant
{

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void _registerPlugin() { }

	public WindowsWebPluginRegistrant() { }

}

