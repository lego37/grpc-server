namespace Vuplex.WebView;

public class WindowsWebView : StandaloneWebView, IWebView
{
	[CompilerGenerated]
	private sealed class <_renderPluginOncePerFrame>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WindowsWebView <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <_renderPluginOncePerFrame>d__10(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private readonly WebPluginType <PluginType>k__BackingField; //Field offset: 0x168
	private readonly WaitForEndOfFrame _waitForEndOfFrame; //Field offset: 0x170

	public override WebPluginType PluginType
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	protected virtual GraphicsDeviceType[] _getSupportedGraphicsApis() { }

	protected virtual TextureFormat _getTextureFormat() { }

	protected virtual StandaloneWebView _instantiate() { }

	[IteratorStateMachine(typeof(<_renderPluginOncePerFrame>d__10))]
	private IEnumerator _renderPluginOncePerFrame() { }

	public WindowsWebView() { }

	public virtual void Dispose() { }

	[CompilerGenerated]
	public override WebPluginType get_PluginType() { }

	public static WindowsWebView Instantiate() { }

	private void OnEnable() { }

	private static int WebView_depositPointer(IntPtr pointer) { }

	private static IntPtr WebView_getRenderFunction() { }

	private static void WebView_removePointer(IntPtr pointer) { }

}

