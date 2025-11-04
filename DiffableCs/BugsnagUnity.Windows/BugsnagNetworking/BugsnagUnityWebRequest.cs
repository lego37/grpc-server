namespace BugsnagNetworking;

public class BugsnagUnityWebRequest : IDisposable
{
	public static RequestEvent OnSend; //Field offset: 0x0
	public static RequestEvent OnComplete; //Field offset: 0x8
	public static RequestEvent OnAbort; //Field offset: 0x10
	public UnityWebRequest UnityWebRequest; //Field offset: 0x10

	public CertificateHandler certificateHandler
	{
		 get { } //Length: 27
		 set { } //Length: 30
	}

	public bool disposeCertificateHandlerOnDispose
	{
		 get { } //Length: 27
		 set { } //Length: 26
	}

	public bool disposeDownloadHandlerOnDispose
	{
		 get { } //Length: 27
		 set { } //Length: 26
	}

	public bool disposeUploadHandlerOnDispose
	{
		 get { } //Length: 27
		 set { } //Length: 26
	}

	public ulong downloadedBytes
	{
		 get { } //Length: 90
	}

	public DownloadHandler downloadHandler
	{
		 get { } //Length: 27
		 set { } //Length: 30
	}

	public float downloadProgress
	{
		 get { } //Length: 248
	}

	public string error
	{
		 get { } //Length: 29
	}

	public bool isDone
	{
		 get { } //Length: 95
	}

	public bool isHttpError
	{
		 get { } //Length: 96
	}

	public bool isModifiable
	{
		 get { } //Length: 90
	}

	public bool isNetworkError
	{
		 get { } //Length: 96
	}

	public static string kHttpVerbCREATE
	{
		 get { } //Length: 49
	}

	public static string kHttpVerbDELETE
	{
		 get { } //Length: 49
	}

	public static string kHttpVerbGET
	{
		 get { } //Length: 49
	}

	public static string kHttpVerbHEAD
	{
		 get { } //Length: 49
	}

	public static string kHttpVerbPOST
	{
		 get { } //Length: 49
	}

	public static string kHttpVerbPUT
	{
		 get { } //Length: 49
	}

	public string method
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public int redirectLimit
	{
		 get { } //Length: 90
		 set { } //Length: 103
	}

	public long responseCode
	{
		 get { } //Length: 90
	}

	public int timeout
	{
		 get { } //Length: 109
		 set { } //Length: 30
	}

	public ulong uploadedBytes
	{
		 get { } //Length: 90
	}

	public UploadHandler uploadHandler
	{
		 get { } //Length: 27
		 set { } //Length: 30
	}

	public float uploadProgress
	{
		 get { } //Length: 248
	}

	public Uri uri
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public string url
	{
		 get { } //Length: 90
		 set { } //Length: 30
	}

	public bool useHttpContinue
	{
		 get { } //Length: 90
		 set { } //Length: 247
	}

	private static BugsnagUnityWebRequest() { }

	public BugsnagUnityWebRequest(Uri uri, string method) { }

	public BugsnagUnityWebRequest(string url, string method) { }

	public BugsnagUnityWebRequest() { }

	public BugsnagUnityWebRequest(string url) { }

	public BugsnagUnityWebRequest(UnityWebRequest unityWebRequest) { }

	public BugsnagUnityWebRequest(Uri uri) { }

	public void Abort() { }

	public static void ClearCookieCache() { }

	public static BugsnagUnityWebRequest Delete(Uri uri) { }

	public static BugsnagUnityWebRequest Delete(string uri) { }

	public override void Dispose() { }

	public static string EscapeURL(string s, Encoding e) { }

	public static string EscapeURL(string s) { }

	public static Byte[] GenerateBoundary() { }

	public static BugsnagUnityWebRequest Get(Uri uri) { }

	public static BugsnagUnityWebRequest Get(string uri) { }

	public CertificateHandler get_certificateHandler() { }

	public bool get_disposeCertificateHandlerOnDispose() { }

	public bool get_disposeDownloadHandlerOnDispose() { }

	public bool get_disposeUploadHandlerOnDispose() { }

	public ulong get_downloadedBytes() { }

	public DownloadHandler get_downloadHandler() { }

	public float get_downloadProgress() { }

	public string get_error() { }

	public bool get_isDone() { }

	public bool get_isHttpError() { }

	public bool get_isModifiable() { }

	public bool get_isNetworkError() { }

	public static string get_kHttpVerbCREATE() { }

	public static string get_kHttpVerbDELETE() { }

	public static string get_kHttpVerbGET() { }

	public static string get_kHttpVerbHEAD() { }

	public static string get_kHttpVerbPOST() { }

	public static string get_kHttpVerbPUT() { }

	public string get_method() { }

	public int get_redirectLimit() { }

	public long get_responseCode() { }

	public int get_timeout() { }

	public ulong get_uploadedBytes() { }

	public UploadHandler get_uploadHandler() { }

	public float get_uploadProgress() { }

	public Uri get_uri() { }

	public string get_url() { }

	public bool get_useHttpContinue() { }

	public string GetRequestHeader(string name) { }

	public string GetResponseHeader(string name) { }

	public Dictionary<String, String> GetResponseHeaders() { }

	public static BugsnagUnityWebRequest Head(string uri) { }

	public static BugsnagUnityWebRequest Head(Uri uri) { }

	public static BugsnagUnityWebRequest Post(Uri uri, string postData) { }

	public static BugsnagUnityWebRequest Post(string uri, List<IMultipartFormSection> multipartFormSections) { }

	public static BugsnagUnityWebRequest Post(string uri, Dictionary<String, String> formFields) { }

	public static BugsnagUnityWebRequest Post(string uri, WWWForm formData) { }

	public static BugsnagUnityWebRequest Post(string uri, string postData) { }

	public static BugsnagUnityWebRequest Post(Uri uri, Dictionary<String, String> formFields) { }

	public static BugsnagUnityWebRequest Post(Uri uri, List<IMultipartFormSection> multipartFormSections) { }

	public static BugsnagUnityWebRequest Post(Uri uri, WWWForm formData) { }

	public static BugsnagUnityWebRequest Post(Uri uri, List<IMultipartFormSection> multipartFormSections, Byte[] boundary) { }

	public static BugsnagUnityWebRequest Post(string uri, List<IMultipartFormSection> multipartFormSections, Byte[] boundary) { }

	public static BugsnagUnityWebRequest Put(Uri uri, string bodyData) { }

	public static BugsnagUnityWebRequest Put(Uri uri, Byte[] bodyData) { }

	public static BugsnagUnityWebRequest Put(string uri, string bodyData) { }

	public static BugsnagUnityWebRequest Put(string uri, Byte[] bodyData) { }

	private void RequestCompleted(AsyncOperation obj) { }

	public UnityWebRequestAsyncOperation SendWebRequest() { }

	public static Byte[] SerializeFormSections(List<IMultipartFormSection> multipartFormSections, Byte[] boundary) { }

	public static Byte[] SerializeSimpleForm(Dictionary<String, String> formFields) { }

	public void set_certificateHandler(CertificateHandler value) { }

	public void set_disposeCertificateHandlerOnDispose(bool value) { }

	public void set_disposeDownloadHandlerOnDispose(bool value) { }

	public void set_disposeUploadHandlerOnDispose(bool value) { }

	public void set_downloadHandler(DownloadHandler value) { }

	public void set_method(string value) { }

	public void set_redirectLimit(int value) { }

	public void set_timeout(int value) { }

	public void set_uploadHandler(UploadHandler value) { }

	public void set_uri(Uri value) { }

	public void set_url(string value) { }

	public void set_useHttpContinue(bool value) { }

	public void SetRequestHeader(string name, string value) { }

	public static string UnEscapeURL(string s) { }

	public static string UnEscapeURL(string s, Encoding e) { }

}

