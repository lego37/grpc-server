namespace Vuplex.WebView;

internal class WindowsWebPlugin : StandaloneWebPlugin, IWebPlugin
{
	private static WindowsWebPlugin _instance; //Field offset: 0x0
	[CompilerGenerated]
	private readonly WebPluginType <Type>k__BackingField; //Field offset: 0x28

	public static WindowsWebPlugin Instance
	{
		 get { } //Length: 639
	}

	public override WebPluginType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public WindowsWebPlugin() { }

	public override IWebView CreateWebView() { }

	public static WindowsWebPlugin get_Instance() { }

	[CompilerGenerated]
	public override WebPluginType get_Type() { }

}

