namespace Vuplex.WebView;

public abstract class StandaloneWebView : BaseWebView, IWithAuth, IWithCursorType, IWithDownloads, IWithFileSelection, IWithIme, IWithKeyDownAndUp, IWithMovablePointer, IWithMutableAudio, IWithNativeJavaScriptDialogs, IWithPdfCreation, IWithPixelDensity, IWithPointerDownAndUp, IWithPopups, IWithSettableUserAgent, IWithTouch
{
	[CompilerGenerated]
	private struct <_initPopup>d__109 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public StandaloneWebView <>4__this; //Field offset: 0x20
		public int width; //Field offset: 0x28
		public int height; //Field offset: 0x2C
		public float pixelDensity; //Field offset: 0x30
		public string popupId; //Field offset: 0x38
		private TaskAwaiter<Task> <>u__1; //Field offset: 0x40
		private TaskAwaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass106_0
	{
		private struct <<HandlePopup>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass106_0 <>4__this; //Field offset: 0x28
			private TaskAwaiter <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public StandaloneWebView popupWebView; //Field offset: 0x10
		public StandaloneWebView <>4__this; //Field offset: 0x18
		public string popupBrowserId; //Field offset: 0x20
		public string url; //Field offset: 0x28

		public <>c__DisplayClass106_0() { }

		[AsyncStateMachine(typeof(<<HandlePopup>b__0>d))]
		internal void <HandlePopup>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass134_0
	{
		public string gameObjectName; //Field offset: 0x10
		public string methodName; //Field offset: 0x18
		public string message; //Field offset: 0x20

		public <>c__DisplayClass134_0() { }

		internal void <_unitySendMessage>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public string resultCallbackId; //Field offset: 0x10
		public StandaloneWebView <>4__this; //Field offset: 0x18
		public StandalonePdfOptions pdfOptions; //Field offset: 0x20

		public <>c__DisplayClass32_0() { }

		internal void <CreatePdf>b__0() { }

	}

	[CompilerGenerated]
	private struct <GetCookie>d__188 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public string url; //Field offset: 0x28
		public string cookieName; //Field offset: 0x30
		public Action<Cookie> callback; //Field offset: 0x38
		private TaskAwaiter<Cookie> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetCookie>d__189 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Cookie> <>t__builder; //Field offset: 0x8
		public string url; //Field offset: 0x20
		public string cookieName; //Field offset: 0x28
		private TaskAwaiter<Cookie[]> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetCookies>d__190 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public string url; //Field offset: 0x28
		public Action<Cookie[]> callback; //Field offset: 0x30
		private TaskAwaiter<Cookie[]> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Init>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public StandaloneWebView <>4__this; //Field offset: 0x20
		public int width; //Field offset: 0x28
		public int height; //Field offset: 0x2C
		private TaskAwaiter<Task> <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetCookie>d__192 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Cookie cookie; //Field offset: 0x28
		public Action<Boolean> callback; //Field offset: 0x30
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static string _cachePathOverride; //Field offset: 0x0
	private const string WEBVIEW_DATA_SUBDIRECTORY_NAME = "Vuplex.WebView"; //Field offset: 0x0
	private static Dictionary<String, Action`1<Cookie[]>> _pendingGetCookiesResultCallbacks; //Field offset: 0x8
	private static Dictionary<String, Action`1<Boolean>> _pendingModifyCookiesResultCallbacks; //Field offset: 0x10
	private static TaskCompletionSource<Boolean> _terminationTaskSource; //Field offset: 0x18
	[CompilerGenerated]
	private EventHandler<DownloadChangedEventArgs> DownloadProgressChanged; //Field offset: 0x120
	[CompilerGenerated]
	private EventHandler<EventArgs`1<Vector2Int>> ImeInputFieldPositionChanged; //Field offset: 0x128
	[CompilerGenerated]
	private EventHandler<PopupRequestedEventArgs> PopupRequested; //Field offset: 0x130
	[CompilerGenerated]
	private float <PixelDensity>k__BackingField; //Field offset: 0x138
	private EventHandler<AuthRequestedEventArgs> _authRequestedHandler; //Field offset: 0x140
	private EventHandler<StandaloneClientCertificateRequestedEventArgs> _clientCertificateRequestedHandler; //Field offset: 0x148
	[CompilerGenerated]
	private EventHandler<EventArgs`1<String>> _cursorTypeChanged; //Field offset: 0x150
	private EventHandler<FileSelectionEventArgs> _fileSelectionHandler; //Field offset: 0x158
	private Dictionary<String, TaskCompletionSource`1<String>> _pendingCreatePdfTaskSources; //Field offset: 0x160

	private event EventHandler<EventArgs`1<String>> _cursorTypeChanged
	{
		[CompilerGenerated]
		private add { } //Length: 358
		[CompilerGenerated]
		private remove { } //Length: 358
	}

	public override event EventHandler<AuthRequestedEventArgs> AuthRequested
	{
		 add { } //Length: 306
		 remove { } //Length: 234
	}

	public event EventHandler<StandaloneClientCertificateRequestedEventArgs> ClientCertificateRequested
	{
		 add { } //Length: 306
		 remove { } //Length: 234
	}

	public override event EventHandler<EventArgs`1<String>> CursorTypeChanged
	{
		 add { } //Length: 444
		 remove { } //Length: 594
	}

	public override event EventHandler<DownloadChangedEventArgs> DownloadProgressChanged
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public override event EventHandler<FileSelectionEventArgs> FileSelectionRequested
	{
		 add { } //Length: 306
		 remove { } //Length: 234
	}

	public override event EventHandler<EventArgs`1<Vector2Int>> ImeInputFieldPositionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public override event EventHandler<PopupRequestedEventArgs> PopupRequested
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public private override float PixelDensity
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	private static Task<Boolean> _deleteCookies(string url = null, string cookieName = null) { }

	protected static string _getCachePath() { }

	[MonoPInvokeCallback(typeof(System.Action`2<System.String, System.String>))]
	private static void _handleGetCookiesResult(string resultCallbackId, string serializedCookies) { }

	[MonoPInvokeCallback(typeof(System.Action`2<System.String, System.Boolean>))]
	private static void _handleModifyCookiesResult(string resultCallbackId, bool success) { }

	[MonoPInvokeCallback(typeof(Action))]
	private static void _handleTerminationFinished() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSplashScreen (3))]
	private static void _initializePlugin() { }

	[AsyncStateMachine(typeof(<_initPopup>d__109))]
	private Task _initPopup(int width, int height, float pixelDensity, string popupId) { }

	protected abstract StandaloneWebView _instantiate() { }

	[MonoPInvokeCallback(typeof(System.Action`1<System.String>))]
	private static void _logError(string message) { }

	[MonoPInvokeCallback(typeof(System.Action`1<System.String>))]
	private static void _logInfo(string message) { }

	[MonoPInvokeCallback(typeof(System.Action`1<System.String>))]
	private static void _logWarning(string message) { }

	private void _pointerDown(Vector2 normalizedPoint, MouseButton mouseButton, int clickCount, bool preventStealingFocus) { }

	private void _pointerUp(Vector2 normalizedPoint, MouseButton mouseButton, int clickCount) { }

	protected virtual void _resize() { }

	private static void _setCachePath(string path, string methodName) { }

	private static void _throwAlreadyInitializedException(string methodName) { }

	[MonoPInvokeCallback(typeof(System.Action`3<System.String, System.String, System.String>))]
	private static void _unitySendMessage(string gameObjectName, string methodName, string message) { }

	private static StandaloneWebView() { }

	protected StandaloneWebView() { }

	[CompilerGenerated]
	private void <HandleAuthRequested>b__98_0(string username, string password) { }

	[CompilerGenerated]
	private void <HandleAuthRequested>b__98_1() { }

	[CompilerGenerated]
	private void <HandleClientCertificateRequested>b__99_0(StandaloneX509Certificate cert) { }

	[CompilerGenerated]
	private void <HandleFileSelectionRequested>b__102_0(String[] filePaths) { }

	[CompilerGenerated]
	private void <HandleFileSelectionRequested>b__102_1() { }

	[CompilerGenerated]
	private void add__cursorTypeChanged(EventHandler<EventArgs`1<String>> value) { }

	public override void add_AuthRequested(EventHandler<AuthRequestedEventArgs> value) { }

	public void add_ClientCertificateRequested(EventHandler<StandaloneClientCertificateRequestedEventArgs> value) { }

	public override void add_CursorTypeChanged(EventHandler<EventArgs`1<String>> value) { }

	[CompilerGenerated]
	public override void add_DownloadProgressChanged(EventHandler<DownloadChangedEventArgs> value) { }

	public override void add_FileSelectionRequested(EventHandler<FileSelectionEventArgs> value) { }

	[CompilerGenerated]
	public override void add_ImeInputFieldPositionChanged(EventHandler<EventArgs`1<Vector2Int>> value) { }

	[CompilerGenerated]
	public override void add_PopupRequested(EventHandler<PopupRequestedEventArgs> value) { }

	public override void CancelImeComposition() { }

	public virtual Task<Boolean> CanGoBack() { }

	public virtual Task<Boolean> CanGoForward() { }

	public virtual Task<Byte[]> CaptureScreenshot() { }

	public static void ClearAllData() { }

	public virtual void Copy() { }

	public Task<String> CreatePdf(StandalonePdfOptions pdfOptions) { }

	public override Task<String> CreatePdf() { }

	public virtual void Cut() { }

	public static Task<Boolean> DeleteAllCookies() { }

	public static Task<Boolean> DeleteCookies(string url, string cookieName = null) { }

	[Obsolete("StandaloneWebView.DispatchTouchEvent() has been renamed to SendTouchEvent(). Please switch to using IWithTouch.SendTouchEvent(): https://developer.vuplex.com/webview/IWithTouch")]
	public void DispatchTouchEvent(TouchEvent touchEvent) { }

	public static void EnableRemoteDebugging(int portNumber) { }

	public virtual void ExecuteJavaScript(string javaScript, Action<String> callback) { }

	public override void FinishImeComposition(string text) { }

	[CompilerGenerated]
	public override float get_PixelDensity() { }

	[AsyncStateMachine(typeof(<GetCookie>d__189))]
	[Obsolete("StandaloneWebView.GetCookie() is now deprecated. Please switch to Web.CookieManager.GetCookies(): https://developer.vuplex.com/webview/CookieManager#GetCookies")]
	public static Task<Cookie> GetCookie(string url, string cookieName) { }

	[AsyncStateMachine(typeof(<GetCookie>d__188))]
	[Obsolete("StandaloneWebView.GetCookie() is now deprecated. Please switch to using Web.CookieManager.GetCookies(): https://developer.vuplex.com/webview/CookieManager#GetCookies")]
	public static void GetCookie(string url, string cookieName, Action<Cookie> callback) { }

	public static Task<Cookie[]> GetCookies(string url, string cookieName = null) { }

	[AsyncStateMachine(typeof(<GetCookies>d__190))]
	[Obsolete("StandaloneWebView.GetCookies(url, callback) is now deprecated. Please switch to Web.CookieManager.GetCookies(): https://developer.vuplex.com/webview/CookieManager#GetCookies")]
	public static void GetCookies(string url, Action<Cookie[]> callback) { }

	public virtual Task<Byte[]> GetRawTextureData() { }

	public static void GloballySetUserAgent(string userAgent) { }

	public static void GloballySetUserAgent(bool mobile) { }

	public virtual void GoBack() { }

	public virtual void GoForward() { }

	private void HandleAuthRequested(string host) { }

	private void HandleClientCertificateRequested(string serializedMessage) { }

	private void HandleCursorTypeChanged(string type) { }

	private void HandleDownloadProgressChanged(string serializedMessage) { }

	private void HandleFileSelectionRequested(string serializedMessage) { }

	private void HandleImeInputFieldPositionChanged(string message) { }

	private void HandlePdfCreated(string message) { }

	private void HandlePopup(string message) { }

	[AsyncStateMachine(typeof(<Init>d__45))]
	public override Task Init(int width, int height) { }

	public override void KeyDown(string key, KeyModifier modifiers) { }

	public override void KeyUp(string key, KeyModifier modifiers) { }

	public virtual void LoadHtml(string html) { }

	public virtual void LoadUrl(string url, Dictionary<String, String> additionalHttpHeaders) { }

	public virtual void LoadUrl(string url) { }

	public override void MovePointer(Vector2 normalizedPoint, bool pointerLeave = false) { }

	public virtual void Paste() { }

	public override void PointerDown(Vector2 point, PointerOptions options) { }

	public override void PointerDown(Vector2 point) { }

	public override void PointerUp(Vector2 point, PointerOptions options) { }

	public override void PointerUp(Vector2 point) { }

	[CompilerGenerated]
	private void remove__cursorTypeChanged(EventHandler<EventArgs`1<String>> value) { }

	public override void remove_AuthRequested(EventHandler<AuthRequestedEventArgs> value) { }

	public void remove_ClientCertificateRequested(EventHandler<StandaloneClientCertificateRequestedEventArgs> value) { }

	public override void remove_CursorTypeChanged(EventHandler<EventArgs`1<String>> value) { }

	[CompilerGenerated]
	public override void remove_DownloadProgressChanged(EventHandler<DownloadChangedEventArgs> value) { }

	public override void remove_FileSelectionRequested(EventHandler<FileSelectionEventArgs> value) { }

	[CompilerGenerated]
	public override void remove_ImeInputFieldPositionChanged(EventHandler<EventArgs`1<Vector2Int>> value) { }

	[CompilerGenerated]
	public override void remove_PopupRequested(EventHandler<PopupRequestedEventArgs> value) { }

	public virtual void SelectAll() { }

	public void SendDevToolsMessage(string messageJson) { }

	public override void SendTouchEvent(TouchEvent touchEvent) { }

	[CompilerGenerated]
	private void set_PixelDensity(float value) { }

	[Obsolete("StandaloneWebView.SetAudioAndVideoCaptureEnabled() is now deprecated. Please switch to Web.SetCameraAndMicrophoneEnabled(): https://developer.vuplex.com/webview/Web#SetCameraAndMicrophoneEnabled")]
	public static void SetAudioAndVideoCaptureEnabled(bool enabled) { }

	public override void SetAudioMuted(bool muted) { }

	public static void SetAutoplayEnabled(bool enabled) { }

	public static void SetCachePath(string absoluteFilePath) { }

	public static void SetCameraAndMicrophoneEnabled(bool enabled) { }

	public static void SetChromiumLogLevel(ChromiumLogLevel level) { }

	public static void SetChromiumLogPath(string absoluteFilePath) { }

	public static void SetCommandLineArguments(string args) { }

	[AsyncStateMachine(typeof(<SetCookie>d__192))]
	[Obsolete("StandaloneWebView.SetCookie(cookie, callback) is now deprecated. Please switch to Web.CookieManager.SetCookie(): https://developer.vuplex.com/webview/CookieManager#SetCookie")]
	public static void SetCookie(Cookie cookie, Action<Boolean> callback) { }

	public static Task<Boolean> SetCookie(Cookie cookie) { }

	public override void SetDownloadsEnabled(bool enabled) { }

	public static void SetIgnoreCertificateErrors(bool ignore) { }

	public override void SetImeComposition(string text) { }

	public void SetNativeFileDialogEnabled(bool enabled) { }

	public override void SetNativeJavaScriptDialogsEnabled(bool enabled) { }

	[Obsolete("StandaloneWebView.SetNativeScriptDialogEnabled() is now deprecated. Please switch to IWithNativeJavaScriptDialogs.SetNativeJavaScriptDialogsEnabled(): https://developer.vuplex.com/webview/IWithNativeJavaScriptDialogs")]
	public void SetNativeScriptDialogEnabled(bool enabled) { }

	public override void SetPixelDensity(float pixelDensity) { }

	public override void SetPopupMode(PopupMode popupMode) { }

	public static void SetScreenSharingEnabled(bool enabled) { }

	public static void SetStorageEnabled(bool enabled) { }

	public static void SetTargetFrameRate(uint targetFrameRate) { }

	public override void SetUserAgent(string userAgent) { }

	public override void SetUserAgent(bool mobile) { }

	public void SetZoomLevel(float zoomLevel) { }

	public static Task TerminateBrowserProcess() { }

	[Obsolete("StandaloneWebView.TerminatePlugin() has been replaced with StandaloneWebView.TerminateBrowserProcess(). Please switch to TerminateBrowserProcess().")]
	public static void TerminatePlugin() { }

	private static bool WebView_browserProcessIsRunning() { }

	private static void WebView_cancelAuth(IntPtr webViewPtr) { }

	private static void WebView_cancelFileSelection(IntPtr webViewPtr) { }

	private static void WebView_cancelImeComposition(IntPtr webViewPtr) { }

	private static void WebView_continueAuth(IntPtr webViewPtr, string username, string password) { }

	private static void WebView_continueFileSelection(IntPtr webViewPtr, string serializedFilePaths) { }

	private static void WebView_copy(IntPtr webViewPtr) { }

	private static void WebView_createPdf(IntPtr webViewPtr, string resultCallbackId, string filePath, string options) { }

	private static void WebView_cut(IntPtr webViewPtr) { }

	private static void WebView_deleteCookies(string url, string cookieName, string resultCallbackId) { }

	private static bool WebView_enableRemoteDebugging(int portNumber) { }

	private static void WebView_finishImeComposition(IntPtr webViewPtr, string text) { }

	private static void WebView_getCookies(string url, string cookieName, string resultCallbackId) { }

	private static void WebView_globallySetUserAgent(string userAgent) { }

	private static void WebView_globallySetUserAgentToMobile(bool mobile) { }

	private static void WebView_initializePlugin(IntPtr terminationFinishedCallback, IntPtr logInfoFunction, IntPtr logWarningFunction, IntPtr logErrorFunction, IntPtr unitySendMessageFunction, IntPtr getCookiesCallback, IntPtr modifyCookiesCallback) { }

	private static void WebView_keyDown(IntPtr webViewPtr, string key, int modifiers) { }

	private static void WebView_keyUp(IntPtr webViewPtr, string key, int modifiers) { }

	private static void WebView_movePointer(IntPtr webViewPtr, int x, int y, bool pointerLeave) { }

	private static IntPtr WebView_new(string gameObjectName, int width, int height, float pixelDensity, string popupBrowserId) { }

	private static void WebView_paste(IntPtr webViewPtr) { }

	private static void WebView_pointerDown(IntPtr webViewPtr, int x, int y, int mouseButton, int clickCount, bool preventStealingFocus) { }

	private static void WebView_pointerUp(IntPtr webViewPtr, int x, int y, int mouseButton, int clickCount) { }

	protected static void WebView_resizeWithPixelDensity(IntPtr webViewPtr, int width, int height, float pixelDensity) { }

	private static void WebView_selectAll(IntPtr webViewPtr) { }

	private static void WebView_selectClientCertificate(IntPtr webViewPtr, int certificateID) { }

	private static void WebView_sendDevToolsMessage(IntPtr webViewPtr, string messageJson) { }

	private static void WebView_sendTouchEvent(IntPtr webViewPtr, int touchID, int type, float pointX, float pointY, float radiusX, float radiusY, float rotationAngle, float pressure) { }

	private static void WebView_setAudioMuted(IntPtr webViewPtr, bool muted) { }

	private static void WebView_setAuthEnabled(IntPtr webViewPtr, bool enabled) { }

	private static bool WebView_setAutoplayEnabled(bool enabled) { }

	private static bool WebView_setCachePath(string cachePath) { }

	private static bool WebView_setCameraAndMicrophoneEnabled(bool enabled) { }

	private static bool WebView_setChromiumLogLevel(int level) { }

	private static bool WebView_setChromiumLogPath(string logPath) { }

	private static void WebView_setClientCertificateSelectionEnabled(IntPtr webViewPtr, bool enabled) { }

	private static bool WebView_setCommandLineArguments(string args) { }

	private static void WebView_setCookie(string serializedCookie, string resultCallbackId) { }

	private static void WebView_setCursorTypeEventsEnabled(IntPtr webViewPtr, bool enabled) { }

	private static void WebView_setDownloadsEnabled(IntPtr webViewPtr, string downloadsDirectoryPath) { }

	private static void WebView_setFileSelectionEnabled(IntPtr webViewPtr, bool enabled) { }

	private static bool WebView_setIgnoreCertificateErrors(bool ignore) { }

	private static void WebView_setImeComposition(IntPtr webViewPtr, string text) { }

	private static void WebView_setNativeFileDialogEnabled(IntPtr webViewPtr, bool enabled) { }

	private static void WebView_setNativeJavaScriptDialogsEnabled(IntPtr webViewPtr, bool enabled) { }

	private static void WebView_setPopupMode(IntPtr webViewPtr, int popupMode) { }

	private static bool WebView_setScreenSharingEnabled(bool enabled) { }

	private static bool WebView_setTargetFrameRate(uint targetFrameRate) { }

	private static void WebView_setUserAgent(IntPtr webViewPtr, string userAgent) { }

	private static void WebView_setUserAgentToMobile(IntPtr webViewPtr, bool mobile) { }

	private static void WebView_setZoomLevel(IntPtr webViewPtr, float zoomLevel) { }

	private static bool WebView_terminateBrowserProcess() { }

	public virtual void ZoomIn() { }

	public virtual void ZoomOut() { }

}

