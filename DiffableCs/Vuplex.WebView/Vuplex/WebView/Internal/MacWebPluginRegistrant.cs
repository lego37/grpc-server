namespace Vuplex.WebView.Internal;

internal class MacWebPluginRegistrant
{

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void _registerPlugin() { }

	public MacWebPluginRegistrant() { }

}

