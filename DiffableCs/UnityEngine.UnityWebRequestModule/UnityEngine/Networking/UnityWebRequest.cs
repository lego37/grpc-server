namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UnityWebRequest.h")]
public class UnityWebRequest : IDisposable
{
	internal enum Result
	{
		InProgress = 0,
		Success = 1,
		ConnectionError = 2,
		ProtocolError = 3,
		DataProcessingError = 4,
	}

	public enum UnityWebRequestError
	{
		OK = 0,
		OKCached = 1,
		Unknown = 2,
		SDKError = 3,
		UnsupportedProtocol = 4,
		MalformattedUrl = 5,
		CannotResolveProxy = 6,
		CannotResolveHost = 7,
		CannotConnectToHost = 8,
		AccessDenied = 9,
		GenericHttpError = 10,
		WriteError = 11,
		ReadError = 12,
		OutOfMemory = 13,
		Timeout = 14,
		HTTPPostError = 15,
		SSLCannotConnect = 16,
		Aborted = 17,
		TooManyRedirects = 18,
		ReceivedNoData = 19,
		SSLNotSupported = 20,
		FailedToSendData = 21,
		FailedToReceiveData = 22,
		SSLCertificateError = 23,
		SSLCipherNotAvailable = 24,
		SSLCACertError = 25,
		UnrecognizedContentEncoding = 26,
		LoginFailed = 27,
		SSLShutdownFailed = 28,
		RedirectLimitInvalid = 29,
		InvalidRedirect = 30,
		CannotModifyRequest = 31,
		HeaderNameContainsInvalidCharacters = 32,
		HeaderValueContainsInvalidCharacters = 33,
		CannotOverrideSystemHeaders = 34,
		AlreadySent = 35,
		InvalidMethod = 36,
		NotImplemented = 37,
		NoInternetConnection = 38,
		DataProcessingError = 39,
		InsecureConnectionNotAllowed = 40,
	}

	public enum UnityWebRequestMethod
	{
		Get = 0,
		Post = 1,
		Put = 2,
		Head = 3,
		Custom = 4,
	}

	public const string kHttpVerbGET = "GET"; //Field offset: 0x0
	public const string kHttpVerbHEAD = "HEAD"; //Field offset: 0x0
	public const string kHttpVerbPOST = "POST"; //Field offset: 0x0
	public const string kHttpVerbPUT = "PUT"; //Field offset: 0x0
	public const string kHttpVerbCREATE = "CREATE"; //Field offset: 0x0
	public const string kHttpVerbDELETE = "DELETE"; //Field offset: 0x0
	internal IntPtr m_Ptr; //Field offset: 0x10
	internal DownloadHandler m_DownloadHandler; //Field offset: 0x18
	internal UploadHandler m_UploadHandler; //Field offset: 0x20
	internal CertificateHandler m_CertificateHandler; //Field offset: 0x28
	internal Uri m_Uri; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposeCertificateHandlerOnDispose>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposeDownloadHandlerOnDispose>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposeUploadHandlerOnDispose>k__BackingField; //Field offset: 0x3A

	public CertificateHandler certificateHandler
	{
		 get { } //Length: 7
		 set { } //Length: 395
	}

	public bool disposeCertificateHandlerOnDispose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool disposeDownloadHandlerOnDispose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool disposeUploadHandlerOnDispose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ulong downloadedBytes
	{
		 get { } //Length: 78
	}

	public DownloadHandler downloadHandler
	{
		 get { } //Length: 7
		 set { } //Length: 395
	}

	public float downloadProgress
	{
		 get { } //Length: 228
	}

	public string error
	{
		 get { } //Length: 632
	}

	public bool isDone
	{
		 get { } //Length: 83
	}

	[Obsolete("UnityWebRequest.isHttpError is deprecated. Use (UnityWebRequest.result == UnityWebRequest.Result.ProtocolError) instead.", False)]
	public bool isHttpError
	{
		 get { } //Length: 84
	}

	public bool isModifiable
	{
		[NativeMethod("IsModifiable")]
		 get { } //Length: 78
	}

	[Obsolete("UnityWebRequest.isNetworkError is deprecated. Use (UnityWebRequest.result == UnityWebRequest.Result.ConnectionError) instead.", False)]
	public bool isNetworkError
	{
		 get { } //Length: 84
	}

	public string method
	{
		 get { } //Length: 301
		 set { } //Length: 837
	}

	public int redirectLimit
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public long responseCode
	{
		 get { } //Length: 78
	}

	public Result result
	{
		[NativeMethod("GetResult")]
		 get { } //Length: 78
	}

	public int timeout
	{
		 get { } //Length: 97
		 set { } //Length: 378
	}

	public ulong uploadedBytes
	{
		 get { } //Length: 78
	}

	public UploadHandler uploadHandler
	{
		 get { } //Length: 7
		 set { } //Length: 395
	}

	public float uploadProgress
	{
		 get { } //Length: 228
	}

	public Uri uri
	{
		 get { } //Length: 253
		 set { } //Length: 314
	}

	public string url
	{
		 get { } //Length: 78
		 set { } //Length: 142
	}

	private bool use100Continue
	{
		private get { } //Length: 78
		private set { } //Length: 93
	}

	public bool useHttpContinue
	{
		 get { } //Length: 78
		 set { } //Length: 239
	}

	public UnityWebRequest(Uri uri, string method) { }

	public UnityWebRequest(Uri uri) { }

	public UnityWebRequest(string url) { }

	public UnityWebRequest() { }

	public UnityWebRequest(string url, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler) { }

	public UnityWebRequest(Uri uri, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler) { }

	public UnityWebRequest(string url, string method) { }

	[NativeMethod(IsThreadSafe = True)]
	public void Abort() { }

	[NativeThrows]
	internal UnityWebRequestAsyncOperation BeginWebRequest() { }

	public static void ClearCookieCache() { }

	private static void ClearCookieCache(string domain, string path) { }

	[NativeThrows]
	internal static IntPtr Create() { }

	public static UnityWebRequest Delete(string uri) { }

	public static UnityWebRequest Delete(Uri uri) { }

	public override void Dispose() { }

	private void DisposeHandlers() { }

	public static string EscapeURL(string s) { }

	public static string EscapeURL(string s, Encoding e) { }

	protected virtual void Finalize() { }

	public static Byte[] GenerateBoundary() { }

	public static UnityWebRequest Get(Uri uri) { }

	public static UnityWebRequest Get(string uri) { }

	public CertificateHandler get_certificateHandler() { }

	[CompilerGenerated]
	public bool get_disposeCertificateHandlerOnDispose() { }

	[CompilerGenerated]
	public bool get_disposeDownloadHandlerOnDispose() { }

	[CompilerGenerated]
	public bool get_disposeUploadHandlerOnDispose() { }

	public ulong get_downloadedBytes() { }

	public DownloadHandler get_downloadHandler() { }

	public float get_downloadProgress() { }

	public string get_error() { }

	public bool get_isDone() { }

	public bool get_isHttpError() { }

	[NativeMethod("IsModifiable")]
	public bool get_isModifiable() { }

	public bool get_isNetworkError() { }

	public string get_method() { }

	public int get_redirectLimit() { }

	public long get_responseCode() { }

	[NativeMethod("GetResult")]
	public Result get_result() { }

	public int get_timeout() { }

	public ulong get_uploadedBytes() { }

	public UploadHandler get_uploadHandler() { }

	public float get_uploadProgress() { }

	public Uri get_uri() { }

	public string get_url() { }

	private bool get_use100Continue() { }

	public bool get_useHttpContinue() { }

	internal string GetCustomMethod() { }

	private float GetDownloadProgress() { }

	private UnityWebRequestError GetError() { }

	[VisibleToOtherModules]
	internal static string GetHTTPStatusString(long responseCode) { }

	internal UnityWebRequestMethod GetMethod() { }

	private int GetRedirectLimit() { }

	public string GetRequestHeader(string name) { }

	public string GetResponseHeader(string name) { }

	internal String[] GetResponseHeaderKeys() { }

	public Dictionary<String, String> GetResponseHeaders() { }

	private int GetTimeoutMsec() { }

	private float GetUploadProgress() { }

	private string GetUrl() { }

	[NativeConditional("ENABLE_UNITYWEBREQUEST")]
	[NativeMethod(IsThreadSafe = True)]
	private static string GetWebErrorString(UnityWebRequestError err) { }

	public static UnityWebRequest Head(string uri) { }

	public static UnityWebRequest Head(Uri uri) { }

	internal void InternalDestroy() { }

	internal void InternalSetCustomMethod(string customMethodName) { }

	private void InternalSetDefaults() { }

	internal void InternalSetMethod(UnityWebRequestMethod methodType) { }

	[NativeMethod("SetRequestHeader")]
	internal UnityWebRequestError InternalSetRequestHeader(string name, string value) { }

	private void InternalSetUrl(string url) { }

	private bool IsExecuting() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("UnityWebRequest.Post with only a string data is obsolete. Use UnityWebRequest.Post with content type argument or UnityWebRequest.PostWwwForm instead (UnityUpgradable) -> [UnityEngine] UnityWebRequest.PostWwwForm(*)", False)]
	public static UnityWebRequest Post(string uri, string postData) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("UnityWebRequest.Post with only a string data is obsolete. Use UnityWebRequest.Post with content type argument or UnityWebRequest.PostWwwForm instead (UnityUpgradable) -> [UnityEngine] UnityWebRequest.PostWwwForm(*)", False)]
	public static UnityWebRequest Post(Uri uri, string postData) { }

	public static UnityWebRequest Post(Uri uri, WWWForm formData) { }

	public static UnityWebRequest Post(string uri, List<IMultipartFormSection> multipartFormSections) { }

	public static UnityWebRequest Post(Uri uri, List<IMultipartFormSection> multipartFormSections) { }

	public static UnityWebRequest Post(string uri, WWWForm formData) { }

	public static UnityWebRequest Post(Uri uri, List<IMultipartFormSection> multipartFormSections, Byte[] boundary) { }

	public static UnityWebRequest Post(string uri, Dictionary<String, String> formFields) { }

	public static UnityWebRequest Post(Uri uri, Dictionary<String, String> formFields) { }

	public static UnityWebRequest Post(string uri, List<IMultipartFormSection> multipartFormSections, Byte[] boundary) { }

	public static UnityWebRequest PostWwwForm(Uri uri, string form) { }

	public static UnityWebRequest PostWwwForm(string uri, string form) { }

	public static UnityWebRequest Put(Uri uri, string bodyData) { }

	public static UnityWebRequest Put(Uri uri, Byte[] bodyData) { }

	public static UnityWebRequest Put(string uri, Byte[] bodyData) { }

	public static UnityWebRequest Put(string uri, string bodyData) { }

	[NativeMethod(IsThreadSafe = True)]
	private void Release() { }

	public UnityWebRequestAsyncOperation SendWebRequest() { }

	public static Byte[] SerializeFormSections(List<IMultipartFormSection> multipartFormSections, Byte[] boundary) { }

	public static Byte[] SerializeSimpleForm(Dictionary<String, String> formFields) { }

	public void set_certificateHandler(CertificateHandler value) { }

	[CompilerGenerated]
	public void set_disposeCertificateHandlerOnDispose(bool value) { }

	[CompilerGenerated]
	public void set_disposeDownloadHandlerOnDispose(bool value) { }

	[CompilerGenerated]
	public void set_disposeUploadHandlerOnDispose(bool value) { }

	public void set_downloadHandler(DownloadHandler value) { }

	public void set_method(string value) { }

	public void set_redirectLimit(int value) { }

	public void set_timeout(int value) { }

	public void set_uploadHandler(UploadHandler value) { }

	public void set_uri(Uri value) { }

	public void set_url(string value) { }

	private void set_use100Continue(bool value) { }

	public void set_useHttpContinue(bool value) { }

	private UnityWebRequestError SetCertificateHandler(CertificateHandler ch) { }

	private UnityWebRequestError SetCustomMethod(string customMethodName) { }

	private UnityWebRequestError SetDownloadHandler(DownloadHandler dh) { }

	private UnityWebRequestError SetMethod(UnityWebRequestMethod methodType) { }

	[NativeThrows]
	private void SetRedirectLimitFromScripting(int limit) { }

	public void SetRequestHeader(string name, string value) { }

	private UnityWebRequestError SetTimeoutMsec(int timeout) { }

	private UnityWebRequestError SetUploadHandler(UploadHandler uh) { }

	private static void SetupPost(UnityWebRequest request, WWWForm formData) { }

	private static void SetupPost(UnityWebRequest request, List<IMultipartFormSection> multipartFormSections, Byte[] boundary) { }

	private static void SetupPost(UnityWebRequest request, Dictionary<String, String> formFields) { }

	private static void SetupPostWwwForm(UnityWebRequest request, string postData) { }

	private UnityWebRequestError SetUrl(string url) { }

	public static string UnEscapeURL(string s) { }

	public static string UnEscapeURL(string s, Encoding e) { }

}

