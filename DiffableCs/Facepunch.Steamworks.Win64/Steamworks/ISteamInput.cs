namespace Steamworks;

internal class ISteamInput : SteamInterface
{

	private static void _ActivateActionSet(IntPtr self, InputHandle_t inputHandle, InputActionSetHandle_t actionSetHandle) { }

	private static void _ActivateActionSetLayer(IntPtr self, InputHandle_t inputHandle, InputActionSetHandle_t actionSetLayerHandle) { }

	private static bool _BNewDataAvailable(IntPtr self) { }

	private static bool _BWaitForData(IntPtr self, bool bWaitForever, uint unTimeout) { }

	private static void _DeactivateActionSetLayer(IntPtr self, InputHandle_t inputHandle, InputActionSetHandle_t actionSetLayerHandle) { }

	private static void _DeactivateAllActionSetLayers(IntPtr self, InputHandle_t inputHandle) { }

	private static void _EnableDeviceCallbacks(IntPtr self) { }

	private static InputActionOrigin _GetActionOriginFromXboxOrigin(IntPtr self, InputHandle_t inputHandle, XboxOrigin eOrigin) { }

	private static InputActionSetHandle_t _GetActionSetHandle(IntPtr self, string pszActionSetName) { }

	private static int _GetActiveActionSetLayers(IntPtr self, InputHandle_t inputHandle, out InputActionSetHandle_t[] handlesOut) { }

	private static AnalogState _GetAnalogActionData(IntPtr self, InputHandle_t inputHandle, InputAnalogActionHandle_t analogActionHandle) { }

	private static InputAnalogActionHandle_t _GetAnalogActionHandle(IntPtr self, string pszActionName) { }

	private static int _GetAnalogActionOrigins(IntPtr self, InputHandle_t inputHandle, InputActionSetHandle_t actionSetHandle, InputAnalogActionHandle_t analogActionHandle, ref InputActionOrigin originsOut) { }

	private static int _GetConnectedControllers(IntPtr self, out InputHandle_t[] handlesOut) { }

	private static InputHandle_t _GetControllerForGamepadIndex(IntPtr self, int nIndex) { }

	private static InputActionSetHandle_t _GetCurrentActionSet(IntPtr self, InputHandle_t inputHandle) { }

	private static bool _GetDeviceBindingRevision(IntPtr self, InputHandle_t inputHandle, ref int pMajor, ref int pMinor) { }

	private static DigitalState _GetDigitalActionData(IntPtr self, InputHandle_t inputHandle, InputDigitalActionHandle_t digitalActionHandle) { }

	private static InputDigitalActionHandle_t _GetDigitalActionHandle(IntPtr self, string pszActionName) { }

	private static int _GetDigitalActionOrigins(IntPtr self, InputHandle_t inputHandle, InputActionSetHandle_t actionSetHandle, InputDigitalActionHandle_t digitalActionHandle, ref InputActionOrigin originsOut) { }

	private static int _GetGamepadIndexForController(IntPtr self, InputHandle_t ulinputHandle) { }

	private static Utf8StringPointer _GetGlyphForActionOrigin_Legacy(IntPtr self, InputActionOrigin eOrigin) { }

	private static Utf8StringPointer _GetGlyphForXboxOrigin(IntPtr self, XboxOrigin eOrigin) { }

	private static Utf8StringPointer _GetGlyphPNGForActionOrigin(IntPtr self, InputActionOrigin eOrigin, GlyphSize eSize, uint unFlags) { }

	private static Utf8StringPointer _GetGlyphSVGForActionOrigin(IntPtr self, InputActionOrigin eOrigin, uint unFlags) { }

	private static InputType _GetInputTypeForHandle(IntPtr self, InputHandle_t inputHandle) { }

	private static MotionState _GetMotionData(IntPtr self, InputHandle_t inputHandle) { }

	private static uint _GetRemotePlaySessionID(IntPtr self, InputHandle_t inputHandle) { }

	private static ushort _GetSessionInputConfigurationSettings(IntPtr self) { }

	private static Utf8StringPointer _GetStringForActionOrigin(IntPtr self, InputActionOrigin eOrigin) { }

	private static Utf8StringPointer _GetStringForAnalogActionName(IntPtr self, InputAnalogActionHandle_t eActionHandle) { }

	private static Utf8StringPointer _GetStringForDigitalActionName(IntPtr self, InputDigitalActionHandle_t eActionHandle) { }

	private static Utf8StringPointer _GetStringForXboxOrigin(IntPtr self, XboxOrigin eOrigin) { }

	private static bool _Init(IntPtr self, bool bExplicitlyCallRunFrame) { }

	private static void _Legacy_TriggerHapticPulse(IntPtr self, InputHandle_t inputHandle, SteamControllerPad eTargetPad, ushort usDurationMicroSec) { }

	private static void _Legacy_TriggerRepeatedHapticPulse(IntPtr self, InputHandle_t inputHandle, SteamControllerPad eTargetPad, ushort usDurationMicroSec, ushort usOffMicroSec, ushort unRepeat, uint nFlags) { }

	private static void _RunFrame(IntPtr self, bool bReservedValue) { }

	private static bool _SetInputActionManifestFilePath(IntPtr self, string pchInputActionManifestAbsolutePath) { }

	private static void _SetLEDColor(IntPtr self, InputHandle_t inputHandle, byte nColorR, byte nColorG, byte nColorB, uint nFlags) { }

	private static bool _ShowBindingPanel(IntPtr self, InputHandle_t inputHandle) { }

	private static bool _Shutdown(IntPtr self) { }

	private static void _StopAnalogActionMomentum(IntPtr self, InputHandle_t inputHandle, InputAnalogActionHandle_t eAction) { }

	private static InputActionOrigin _TranslateActionOrigin(IntPtr self, InputType eDestinationInputType, InputActionOrigin eSourceOrigin) { }

	private static void _TriggerSimpleHapticEvent(IntPtr self, InputHandle_t inputHandle, ControllerHapticLocation eHapticLocation, byte nIntensity, char nGainDB, byte nOtherIntensity, char nOtherGainDB) { }

	private static void _TriggerVibration(IntPtr self, InputHandle_t inputHandle, ushort usLeftSpeed, ushort usRightSpeed) { }

	private static void _TriggerVibrationExtended(IntPtr self, InputHandle_t inputHandle, ushort usLeftSpeed, ushort usRightSpeed, ushort usLeftTriggerSpeed, ushort usRightTriggerSpeed) { }

	internal ISteamInput(bool IsGameServer) { }

	internal void ActivateActionSet(InputHandle_t inputHandle, InputActionSetHandle_t actionSetHandle) { }

	internal void ActivateActionSetLayer(InputHandle_t inputHandle, InputActionSetHandle_t actionSetLayerHandle) { }

	internal bool BNewDataAvailable() { }

	internal bool BWaitForData(bool bWaitForever, uint unTimeout) { }

	internal void DeactivateActionSetLayer(InputHandle_t inputHandle, InputActionSetHandle_t actionSetLayerHandle) { }

	internal void DeactivateAllActionSetLayers(InputHandle_t inputHandle) { }

	internal void EnableDeviceCallbacks() { }

	internal InputActionOrigin GetActionOriginFromXboxOrigin(InputHandle_t inputHandle, XboxOrigin eOrigin) { }

	internal InputActionSetHandle_t GetActionSetHandle(string pszActionSetName) { }

	internal int GetActiveActionSetLayers(InputHandle_t inputHandle, out InputActionSetHandle_t[] handlesOut) { }

	internal AnalogState GetAnalogActionData(InputHandle_t inputHandle, InputAnalogActionHandle_t analogActionHandle) { }

	internal InputAnalogActionHandle_t GetAnalogActionHandle(string pszActionName) { }

	internal int GetAnalogActionOrigins(InputHandle_t inputHandle, InputActionSetHandle_t actionSetHandle, InputAnalogActionHandle_t analogActionHandle, ref InputActionOrigin originsOut) { }

	internal int GetConnectedControllers(out InputHandle_t[] handlesOut) { }

	internal InputHandle_t GetControllerForGamepadIndex(int nIndex) { }

	internal InputActionSetHandle_t GetCurrentActionSet(InputHandle_t inputHandle) { }

	internal bool GetDeviceBindingRevision(InputHandle_t inputHandle, ref int pMajor, ref int pMinor) { }

	internal DigitalState GetDigitalActionData(InputHandle_t inputHandle, InputDigitalActionHandle_t digitalActionHandle) { }

	internal InputDigitalActionHandle_t GetDigitalActionHandle(string pszActionName) { }

	internal int GetDigitalActionOrigins(InputHandle_t inputHandle, InputActionSetHandle_t actionSetHandle, InputDigitalActionHandle_t digitalActionHandle, ref InputActionOrigin originsOut) { }

	internal int GetGamepadIndexForController(InputHandle_t ulinputHandle) { }

	internal string GetGlyphForActionOrigin_Legacy(InputActionOrigin eOrigin) { }

	internal string GetGlyphForXboxOrigin(XboxOrigin eOrigin) { }

	internal string GetGlyphPNGForActionOrigin(InputActionOrigin eOrigin, GlyphSize eSize, uint unFlags) { }

	internal string GetGlyphSVGForActionOrigin(InputActionOrigin eOrigin, uint unFlags) { }

	internal InputType GetInputTypeForHandle(InputHandle_t inputHandle) { }

	internal MotionState GetMotionData(InputHandle_t inputHandle) { }

	internal uint GetRemotePlaySessionID(InputHandle_t inputHandle) { }

	internal ushort GetSessionInputConfigurationSettings() { }

	internal string GetStringForActionOrigin(InputActionOrigin eOrigin) { }

	internal string GetStringForAnalogActionName(InputAnalogActionHandle_t eActionHandle) { }

	internal string GetStringForDigitalActionName(InputDigitalActionHandle_t eActionHandle) { }

	internal string GetStringForXboxOrigin(XboxOrigin eOrigin) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool Init(bool bExplicitlyCallRunFrame) { }

	internal void Legacy_TriggerHapticPulse(InputHandle_t inputHandle, SteamControllerPad eTargetPad, ushort usDurationMicroSec) { }

	internal void Legacy_TriggerRepeatedHapticPulse(InputHandle_t inputHandle, SteamControllerPad eTargetPad, ushort usDurationMicroSec, ushort usOffMicroSec, ushort unRepeat, uint nFlags) { }

	internal void RunFrame(bool bReservedValue) { }

	internal bool SetInputActionManifestFilePath(string pchInputActionManifestAbsolutePath) { }

	internal void SetLEDColor(InputHandle_t inputHandle, byte nColorR, byte nColorG, byte nColorB, uint nFlags) { }

	internal bool ShowBindingPanel(InputHandle_t inputHandle) { }

	internal bool Shutdown() { }

	internal static IntPtr SteamAPI_SteamInput_v006() { }

	internal void StopAnalogActionMomentum(InputHandle_t inputHandle, InputAnalogActionHandle_t eAction) { }

	internal InputActionOrigin TranslateActionOrigin(InputType eDestinationInputType, InputActionOrigin eSourceOrigin) { }

	internal void TriggerSimpleHapticEvent(InputHandle_t inputHandle, ControllerHapticLocation eHapticLocation, byte nIntensity, char nGainDB, byte nOtherIntensity, char nOtherGainDB) { }

	internal void TriggerVibration(InputHandle_t inputHandle, ushort usLeftSpeed, ushort usRightSpeed) { }

	internal void TriggerVibrationExtended(InputHandle_t inputHandle, ushort usLeftSpeed, ushort usRightSpeed, ushort usLeftTriggerSpeed, ushort usRightTriggerSpeed) { }

}

