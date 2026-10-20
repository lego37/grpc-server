namespace Steamworks;

internal class ISteamHTTP : SteamInterface
{

	private static HTTPCookieContainerHandle _CreateCookieContainer(IntPtr self, bool bAllowResponsesToModify) { }

	private static HTTPRequestHandle _CreateHTTPRequest(IntPtr self, HTTPMethod eHTTPRequestMethod, string pchAbsoluteURL) { }

	private static bool _DeferHTTPRequest(IntPtr self, HTTPRequestHandle hRequest) { }

	private static bool _GetHTTPDownloadProgressPct(IntPtr self, HTTPRequestHandle hRequest, ref float pflPercentOut) { }

	private static bool _GetHTTPRequestWasTimedOut(IntPtr self, HTTPRequestHandle hRequest, ref bool pbWasTimedOut) { }

	private static bool _GetHTTPResponseBodyData(IntPtr self, HTTPRequestHandle hRequest, ref byte pBodyDataBuffer, uint unBufferSize) { }

	private static bool _GetHTTPResponseBodySize(IntPtr self, HTTPRequestHandle hRequest, ref uint unBodySize) { }

	private static bool _GetHTTPResponseHeaderSize(IntPtr self, HTTPRequestHandle hRequest, string pchHeaderName, ref uint unResponseHeaderSize) { }

	private static bool _GetHTTPResponseHeaderValue(IntPtr self, HTTPRequestHandle hRequest, string pchHeaderName, ref byte pHeaderValueBuffer, uint unBufferSize) { }

	private static bool _GetHTTPStreamingResponseBodyData(IntPtr self, HTTPRequestHandle hRequest, uint cOffset, ref byte pBodyDataBuffer, uint unBufferSize) { }

	private static bool _PrioritizeHTTPRequest(IntPtr self, HTTPRequestHandle hRequest) { }

	private static bool _ReleaseCookieContainer(IntPtr self, HTTPCookieContainerHandle hCookieContainer) { }

	private static bool _ReleaseHTTPRequest(IntPtr self, HTTPRequestHandle hRequest) { }

	private static bool _SendHTTPRequest(IntPtr self, HTTPRequestHandle hRequest, ref SteamAPICall_t pCallHandle) { }

	private static bool _SendHTTPRequestAndStreamResponse(IntPtr self, HTTPRequestHandle hRequest, ref SteamAPICall_t pCallHandle) { }

	private static bool _SetCookie(IntPtr self, HTTPCookieContainerHandle hCookieContainer, string pchHost, string pchUrl, string pchCookie) { }

	private static bool _SetHTTPRequestAbsoluteTimeoutMS(IntPtr self, HTTPRequestHandle hRequest, uint unMilliseconds) { }

	private static bool _SetHTTPRequestContextValue(IntPtr self, HTTPRequestHandle hRequest, ulong ulContextValue) { }

	private static bool _SetHTTPRequestCookieContainer(IntPtr self, HTTPRequestHandle hRequest, HTTPCookieContainerHandle hCookieContainer) { }

	private static bool _SetHTTPRequestGetOrPostParameter(IntPtr self, HTTPRequestHandle hRequest, string pchParamName, string pchParamValue) { }

	private static bool _SetHTTPRequestHeaderValue(IntPtr self, HTTPRequestHandle hRequest, string pchHeaderName, string pchHeaderValue) { }

	private static bool _SetHTTPRequestNetworkActivityTimeout(IntPtr self, HTTPRequestHandle hRequest, uint unTimeoutSeconds) { }

	private static bool _SetHTTPRequestRawPostBody(IntPtr self, HTTPRequestHandle hRequest, string pchContentType, out Byte[] pubBody, uint unBodyLen) { }

	private static bool _SetHTTPRequestRequiresVerifiedCertificate(IntPtr self, HTTPRequestHandle hRequest, bool bRequireVerifiedCertificate) { }

	private static bool _SetHTTPRequestUserAgentInfo(IntPtr self, HTTPRequestHandle hRequest, string pchUserAgentInfo) { }

	internal ISteamHTTP(bool IsGameServer) { }

	internal HTTPCookieContainerHandle CreateCookieContainer(bool bAllowResponsesToModify) { }

	internal HTTPRequestHandle CreateHTTPRequest(HTTPMethod eHTTPRequestMethod, string pchAbsoluteURL) { }

	internal bool DeferHTTPRequest(HTTPRequestHandle hRequest) { }

	internal bool GetHTTPDownloadProgressPct(HTTPRequestHandle hRequest, ref float pflPercentOut) { }

	internal bool GetHTTPRequestWasTimedOut(HTTPRequestHandle hRequest, ref bool pbWasTimedOut) { }

	internal bool GetHTTPResponseBodyData(HTTPRequestHandle hRequest, ref byte pBodyDataBuffer, uint unBufferSize) { }

	internal bool GetHTTPResponseBodySize(HTTPRequestHandle hRequest, ref uint unBodySize) { }

	internal bool GetHTTPResponseHeaderSize(HTTPRequestHandle hRequest, string pchHeaderName, ref uint unResponseHeaderSize) { }

	internal bool GetHTTPResponseHeaderValue(HTTPRequestHandle hRequest, string pchHeaderName, ref byte pHeaderValueBuffer, uint unBufferSize) { }

	internal bool GetHTTPStreamingResponseBodyData(HTTPRequestHandle hRequest, uint cOffset, ref byte pBodyDataBuffer, uint unBufferSize) { }

	public virtual IntPtr GetServerInterfacePointer() { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool PrioritizeHTTPRequest(HTTPRequestHandle hRequest) { }

	internal bool ReleaseCookieContainer(HTTPCookieContainerHandle hCookieContainer) { }

	internal bool ReleaseHTTPRequest(HTTPRequestHandle hRequest) { }

	internal bool SendHTTPRequest(HTTPRequestHandle hRequest, ref SteamAPICall_t pCallHandle) { }

	internal bool SendHTTPRequestAndStreamResponse(HTTPRequestHandle hRequest, ref SteamAPICall_t pCallHandle) { }

	internal bool SetCookie(HTTPCookieContainerHandle hCookieContainer, string pchHost, string pchUrl, string pchCookie) { }

	internal bool SetHTTPRequestAbsoluteTimeoutMS(HTTPRequestHandle hRequest, uint unMilliseconds) { }

	internal bool SetHTTPRequestContextValue(HTTPRequestHandle hRequest, ulong ulContextValue) { }

	internal bool SetHTTPRequestCookieContainer(HTTPRequestHandle hRequest, HTTPCookieContainerHandle hCookieContainer) { }

	internal bool SetHTTPRequestGetOrPostParameter(HTTPRequestHandle hRequest, string pchParamName, string pchParamValue) { }

	internal bool SetHTTPRequestHeaderValue(HTTPRequestHandle hRequest, string pchHeaderName, string pchHeaderValue) { }

	internal bool SetHTTPRequestNetworkActivityTimeout(HTTPRequestHandle hRequest, uint unTimeoutSeconds) { }

	internal bool SetHTTPRequestRawPostBody(HTTPRequestHandle hRequest, string pchContentType, out Byte[] pubBody, uint unBodyLen) { }

	internal bool SetHTTPRequestRequiresVerifiedCertificate(HTTPRequestHandle hRequest, bool bRequireVerifiedCertificate) { }

	internal bool SetHTTPRequestUserAgentInfo(HTTPRequestHandle hRequest, string pchUserAgentInfo) { }

	internal static IntPtr SteamAPI_SteamGameServerHTTP_v003() { }

	internal static IntPtr SteamAPI_SteamHTTP_v003() { }

}

