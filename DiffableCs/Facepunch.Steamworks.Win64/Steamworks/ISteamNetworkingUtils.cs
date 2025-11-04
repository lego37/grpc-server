namespace Steamworks;

internal class ISteamNetworkingUtils : SteamInterface
{

	private static NetMsg* _AllocateMessage(IntPtr self, int cbAllocateBuffer) { }

	private static bool _CheckPingDataUpToDate(IntPtr self, float flMaxAgeSeconds) { }

	private static void _ConvertPingLocationToString(IntPtr self, ref NetPingLocation location, IntPtr pszBuf, int cchBufSize) { }

	private static int _EstimatePingTimeBetweenTwoLocations(IntPtr self, ref NetPingLocation location1, ref NetPingLocation location2) { }

	private static int _EstimatePingTimeFromLocalHost(IntPtr self, ref NetPingLocation remoteLocation) { }

	private static NetConfigResult _GetConfigValue(IntPtr self, NetConfig eValue, NetConfigScope eScopeType, IntPtr scopeObj, ref NetConfigType pOutDataType, IntPtr pResult, ref UIntPtr cbResult) { }

	private static Utf8StringPointer _GetConfigValueInfo(IntPtr self, NetConfig eValue, ref NetConfigType pOutDataType, out NetConfigScope[] pOutScope) { }

	private static int _GetDirectPingToPOP(IntPtr self, SteamNetworkingPOPID popID) { }

	private static SteamNetworkingFakeIPType _GetIPv4FakeIPType(IntPtr self, uint nIPv4) { }

	private static float _GetLocalPingLocation(IntPtr self, ref NetPingLocation result) { }

	private static long _GetLocalTimestamp(IntPtr self) { }

	private static int _GetPingToDataCenter(IntPtr self, SteamNetworkingPOPID popID, ref SteamNetworkingPOPID pViaRelayPoP) { }

	private static int _GetPOPCount(IntPtr self) { }

	private static int _GetPOPList(IntPtr self, ref SteamNetworkingPOPID list, int nListSz) { }

	private static Result _GetRealIdentityForFakeIP(IntPtr self, ref NetAddress fakeIP, out NetIdentity[] pOutRealIdentity) { }

	private static SteamNetworkingAvailability _GetRelayNetworkStatus(IntPtr self, ref SteamRelayNetworkStatus_t pDetails) { }

	private static void _InitRelayNetworkAccess(IntPtr self) { }

	private static bool _IsFakeIPv4(IntPtr self, uint nIPv4) { }

	private static NetConfig _IterateGenericEditableConfigValues(IntPtr self, NetConfig eCurrent, bool bEnumerateDevVars) { }

	private static bool _ParsePingLocationString(IntPtr self, string pszString, ref NetPingLocation result) { }

	private static bool _SetConfigValue(IntPtr self, NetConfig eValue, NetConfigScope eScopeType, IntPtr scopeObj, NetConfigType eDataType, IntPtr pArg) { }

	private static bool _SetConfigValueStruct(IntPtr self, ref NetKeyValue opt, NetConfigScope eScopeType, IntPtr scopeObj) { }

	private static bool _SetConnectionConfigValueFloat(IntPtr self, Connection hConn, NetConfig eValue, float val) { }

	private static bool _SetConnectionConfigValueInt32(IntPtr self, Connection hConn, NetConfig eValue, int val) { }

	private static bool _SetConnectionConfigValueString(IntPtr self, Connection hConn, NetConfig eValue, string val) { }

	private static void _SetDebugOutputFunction(IntPtr self, NetDebugOutput eDetailLevel, NetDebugFunc pfnFunc) { }

	private static bool _SetGlobalCallback_FakeIPResult(IntPtr self, FnSteamNetworkingFakeIPResult fnCallback) { }

	private static bool _SetGlobalCallback_MessagesSessionFailed(IntPtr self, FnSteamNetworkingMessagesSessionFailed fnCallback) { }

	private static bool _SetGlobalCallback_MessagesSessionRequest(IntPtr self, FnSteamNetworkingMessagesSessionRequest fnCallback) { }

	private static bool _SetGlobalCallback_SteamNetAuthenticationStatusChanged(IntPtr self, FnSteamNetAuthenticationStatusChanged fnCallback) { }

	private static bool _SetGlobalCallback_SteamNetConnectionStatusChanged(IntPtr self, FnSteamNetConnectionStatusChanged fnCallback) { }

	private static bool _SetGlobalCallback_SteamRelayNetworkStatusChanged(IntPtr self, FnSteamRelayNetworkStatusChanged fnCallback) { }

	private static bool _SetGlobalConfigValueFloat(IntPtr self, NetConfig eValue, float val) { }

	private static bool _SetGlobalConfigValueInt32(IntPtr self, NetConfig eValue, int val) { }

	private static bool _SetGlobalConfigValuePtr(IntPtr self, NetConfig eValue, IntPtr val) { }

	private static bool _SetGlobalConfigValueString(IntPtr self, NetConfig eValue, string val) { }

	private static bool _SteamNetworkingIdentity_ParseString(IntPtr self, ref NetIdentity pIdentity, string pszStr) { }

	private static void _SteamNetworkingIdentity_ToString(IntPtr self, ref NetIdentity identity, IntPtr buf, uint cbBuf) { }

	private static SteamNetworkingFakeIPType _SteamNetworkingIPAddr_GetFakeIPType(IntPtr self, ref NetAddress addr) { }

	private static bool _SteamNetworkingIPAddr_ParseString(IntPtr self, ref NetAddress pAddr, string pszStr) { }

	private static void _SteamNetworkingIPAddr_ToString(IntPtr self, ref NetAddress addr, IntPtr buf, uint cbBuf, bool bWithPort) { }

	internal ISteamNetworkingUtils(bool IsGameServer) { }

	internal NetMsg* AllocateMessage(int cbAllocateBuffer) { }

	internal bool CheckPingDataUpToDate(float flMaxAgeSeconds) { }

	internal void ConvertPingLocationToString(ref NetPingLocation location, out string pszBuf) { }

	internal int EstimatePingTimeBetweenTwoLocations(ref NetPingLocation location1, ref NetPingLocation location2) { }

	internal int EstimatePingTimeFromLocalHost(ref NetPingLocation remoteLocation) { }

	internal NetConfigResult GetConfigValue(NetConfig eValue, NetConfigScope eScopeType, IntPtr scopeObj, ref NetConfigType pOutDataType, IntPtr pResult, ref UIntPtr cbResult) { }

	internal string GetConfigValueInfo(NetConfig eValue, ref NetConfigType pOutDataType, out NetConfigScope[] pOutScope) { }

	internal int GetDirectPingToPOP(SteamNetworkingPOPID popID) { }

	public virtual IntPtr GetGlobalInterfacePointer() { }

	internal SteamNetworkingFakeIPType GetIPv4FakeIPType(uint nIPv4) { }

	internal float GetLocalPingLocation(ref NetPingLocation result) { }

	internal long GetLocalTimestamp() { }

	internal int GetPingToDataCenter(SteamNetworkingPOPID popID, ref SteamNetworkingPOPID pViaRelayPoP) { }

	internal int GetPOPCount() { }

	internal int GetPOPList(ref SteamNetworkingPOPID list, int nListSz) { }

	internal Result GetRealIdentityForFakeIP(ref NetAddress fakeIP, out NetIdentity[] pOutRealIdentity) { }

	internal SteamNetworkingAvailability GetRelayNetworkStatus(ref SteamRelayNetworkStatus_t pDetails) { }

	internal void InitRelayNetworkAccess() { }

	internal bool IsFakeIPv4(uint nIPv4) { }

	internal NetConfig IterateGenericEditableConfigValues(NetConfig eCurrent, bool bEnumerateDevVars) { }

	internal bool ParsePingLocationString(string pszString, ref NetPingLocation result) { }

	internal bool SetConfigValue(NetConfig eValue, NetConfigScope eScopeType, IntPtr scopeObj, NetConfigType eDataType, IntPtr pArg) { }

	internal bool SetConfigValueStruct(ref NetKeyValue opt, NetConfigScope eScopeType, IntPtr scopeObj) { }

	internal bool SetConnectionConfigValueFloat(Connection hConn, NetConfig eValue, float val) { }

	internal bool SetConnectionConfigValueInt32(Connection hConn, NetConfig eValue, int val) { }

	internal bool SetConnectionConfigValueString(Connection hConn, NetConfig eValue, string val) { }

	internal void SetDebugOutputFunction(NetDebugOutput eDetailLevel, NetDebugFunc pfnFunc) { }

	internal bool SetGlobalCallback_FakeIPResult(FnSteamNetworkingFakeIPResult fnCallback) { }

	internal bool SetGlobalCallback_MessagesSessionFailed(FnSteamNetworkingMessagesSessionFailed fnCallback) { }

	internal bool SetGlobalCallback_MessagesSessionRequest(FnSteamNetworkingMessagesSessionRequest fnCallback) { }

	internal bool SetGlobalCallback_SteamNetAuthenticationStatusChanged(FnSteamNetAuthenticationStatusChanged fnCallback) { }

	internal bool SetGlobalCallback_SteamNetConnectionStatusChanged(FnSteamNetConnectionStatusChanged fnCallback) { }

	internal bool SetGlobalCallback_SteamRelayNetworkStatusChanged(FnSteamRelayNetworkStatusChanged fnCallback) { }

	internal bool SetGlobalConfigValueFloat(NetConfig eValue, float val) { }

	internal bool SetGlobalConfigValueInt32(NetConfig eValue, int val) { }

	internal bool SetGlobalConfigValuePtr(NetConfig eValue, IntPtr val) { }

	internal bool SetGlobalConfigValueString(NetConfig eValue, string val) { }

	internal static IntPtr SteamAPI_SteamNetworkingUtils_SteamAPI_v004() { }

	internal bool SteamNetworkingIdentity_ParseString(ref NetIdentity pIdentity, string pszStr) { }

	internal void SteamNetworkingIdentity_ToString(ref NetIdentity identity, out string buf) { }

	internal SteamNetworkingFakeIPType SteamNetworkingIPAddr_GetFakeIPType(ref NetAddress addr) { }

	internal bool SteamNetworkingIPAddr_ParseString(ref NetAddress pAddr, string pszStr) { }

	internal void SteamNetworkingIPAddr_ToString(ref NetAddress addr, out string buf, bool bWithPort) { }

}

