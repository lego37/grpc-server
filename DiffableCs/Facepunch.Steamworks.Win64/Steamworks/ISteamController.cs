namespace Steamworks;

internal class ISteamController : SteamInterface
{

	private static void _ActivateActionSet(IntPtr self, ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetHandle) { }

	private static void _ActivateActionSetLayer(IntPtr self, ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetLayerHandle) { }

	private static void _DeactivateActionSetLayer(IntPtr self, ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetLayerHandle) { }

	private static void _DeactivateAllActionSetLayers(IntPtr self, ControllerHandle_t controllerHandle) { }

	private static ControllerActionOrigin _GetActionOriginFromXboxOrigin(IntPtr self, ControllerHandle_t controllerHandle, XboxOrigin eOrigin) { }

	private static ControllerActionSetHandle_t _GetActionSetHandle(IntPtr self, string pszActionSetName) { }

	private static int _GetActiveActionSetLayers(IntPtr self, ControllerHandle_t controllerHandle, out ControllerActionSetHandle_t[] handlesOut) { }

	private static AnalogState _GetAnalogActionData(IntPtr self, ControllerHandle_t controllerHandle, ControllerAnalogActionHandle_t analogActionHandle) { }

	private static ControllerAnalogActionHandle_t _GetAnalogActionHandle(IntPtr self, string pszActionName) { }

	private static int _GetAnalogActionOrigins(IntPtr self, ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetHandle, ControllerAnalogActionHandle_t analogActionHandle, ref ControllerActionOrigin originsOut) { }

	private static int _GetConnectedControllers(IntPtr self, out ControllerHandle_t[] handlesOut) { }

	private static bool _GetControllerBindingRevision(IntPtr self, ControllerHandle_t controllerHandle, ref int pMajor, ref int pMinor) { }

	private static ControllerHandle_t _GetControllerForGamepadIndex(IntPtr self, int nIndex) { }

	private static ControllerActionSetHandle_t _GetCurrentActionSet(IntPtr self, ControllerHandle_t controllerHandle) { }

	private static DigitalState _GetDigitalActionData(IntPtr self, ControllerHandle_t controllerHandle, ControllerDigitalActionHandle_t digitalActionHandle) { }

	private static ControllerDigitalActionHandle_t _GetDigitalActionHandle(IntPtr self, string pszActionName) { }

	private static int _GetDigitalActionOrigins(IntPtr self, ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetHandle, ControllerDigitalActionHandle_t digitalActionHandle, ref ControllerActionOrigin originsOut) { }

	private static int _GetGamepadIndexForController(IntPtr self, ControllerHandle_t ulControllerHandle) { }

	private static Utf8StringPointer _GetGlyphForActionOrigin(IntPtr self, ControllerActionOrigin eOrigin) { }

	private static Utf8StringPointer _GetGlyphForXboxOrigin(IntPtr self, XboxOrigin eOrigin) { }

	private static InputType _GetInputTypeForHandle(IntPtr self, ControllerHandle_t controllerHandle) { }

	private static MotionState _GetMotionData(IntPtr self, ControllerHandle_t controllerHandle) { }

	private static Utf8StringPointer _GetStringForActionOrigin(IntPtr self, ControllerActionOrigin eOrigin) { }

	private static Utf8StringPointer _GetStringForXboxOrigin(IntPtr self, XboxOrigin eOrigin) { }

	private static bool _Init(IntPtr self) { }

	private static void _RunFrame(IntPtr self) { }

	private static void _SetLEDColor(IntPtr self, ControllerHandle_t controllerHandle, byte nColorR, byte nColorG, byte nColorB, uint nFlags) { }

	private static bool _ShowBindingPanel(IntPtr self, ControllerHandle_t controllerHandle) { }

	private static bool _Shutdown(IntPtr self) { }

	private static void _StopAnalogActionMomentum(IntPtr self, ControllerHandle_t controllerHandle, ControllerAnalogActionHandle_t eAction) { }

	private static ControllerActionOrigin _TranslateActionOrigin(IntPtr self, InputType eDestinationInputType, ControllerActionOrigin eSourceOrigin) { }

	private static void _TriggerHapticPulse(IntPtr self, ControllerHandle_t controllerHandle, SteamControllerPad eTargetPad, ushort usDurationMicroSec) { }

	private static void _TriggerRepeatedHapticPulse(IntPtr self, ControllerHandle_t controllerHandle, SteamControllerPad eTargetPad, ushort usDurationMicroSec, ushort usOffMicroSec, ushort unRepeat, uint nFlags) { }

	private static void _TriggerVibration(IntPtr self, ControllerHandle_t controllerHandle, ushort usLeftSpeed, ushort usRightSpeed) { }

	internal ISteamController(bool IsGameServer) { }

	internal void ActivateActionSet(ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetHandle) { }

	internal void ActivateActionSetLayer(ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetLayerHandle) { }

	internal void DeactivateActionSetLayer(ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetLayerHandle) { }

	internal void DeactivateAllActionSetLayers(ControllerHandle_t controllerHandle) { }

	internal ControllerActionOrigin GetActionOriginFromXboxOrigin(ControllerHandle_t controllerHandle, XboxOrigin eOrigin) { }

	internal ControllerActionSetHandle_t GetActionSetHandle(string pszActionSetName) { }

	internal int GetActiveActionSetLayers(ControllerHandle_t controllerHandle, out ControllerActionSetHandle_t[] handlesOut) { }

	internal AnalogState GetAnalogActionData(ControllerHandle_t controllerHandle, ControllerAnalogActionHandle_t analogActionHandle) { }

	internal ControllerAnalogActionHandle_t GetAnalogActionHandle(string pszActionName) { }

	internal int GetAnalogActionOrigins(ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetHandle, ControllerAnalogActionHandle_t analogActionHandle, ref ControllerActionOrigin originsOut) { }

	internal int GetConnectedControllers(out ControllerHandle_t[] handlesOut) { }

	internal bool GetControllerBindingRevision(ControllerHandle_t controllerHandle, ref int pMajor, ref int pMinor) { }

	internal ControllerHandle_t GetControllerForGamepadIndex(int nIndex) { }

	internal ControllerActionSetHandle_t GetCurrentActionSet(ControllerHandle_t controllerHandle) { }

	internal DigitalState GetDigitalActionData(ControllerHandle_t controllerHandle, ControllerDigitalActionHandle_t digitalActionHandle) { }

	internal ControllerDigitalActionHandle_t GetDigitalActionHandle(string pszActionName) { }

	internal int GetDigitalActionOrigins(ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetHandle, ControllerDigitalActionHandle_t digitalActionHandle, ref ControllerActionOrigin originsOut) { }

	internal int GetGamepadIndexForController(ControllerHandle_t ulControllerHandle) { }

	internal string GetGlyphForActionOrigin(ControllerActionOrigin eOrigin) { }

	internal string GetGlyphForXboxOrigin(XboxOrigin eOrigin) { }

	internal InputType GetInputTypeForHandle(ControllerHandle_t controllerHandle) { }

	internal MotionState GetMotionData(ControllerHandle_t controllerHandle) { }

	internal string GetStringForActionOrigin(ControllerActionOrigin eOrigin) { }

	internal string GetStringForXboxOrigin(XboxOrigin eOrigin) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool Init() { }

	internal void RunFrame() { }

	internal void SetLEDColor(ControllerHandle_t controllerHandle, byte nColorR, byte nColorG, byte nColorB, uint nFlags) { }

	internal bool ShowBindingPanel(ControllerHandle_t controllerHandle) { }

	internal bool Shutdown() { }

	internal static IntPtr SteamAPI_SteamController_v008() { }

	internal void StopAnalogActionMomentum(ControllerHandle_t controllerHandle, ControllerAnalogActionHandle_t eAction) { }

	internal ControllerActionOrigin TranslateActionOrigin(InputType eDestinationInputType, ControllerActionOrigin eSourceOrigin) { }

	internal void TriggerHapticPulse(ControllerHandle_t controllerHandle, SteamControllerPad eTargetPad, ushort usDurationMicroSec) { }

	internal void TriggerRepeatedHapticPulse(ControllerHandle_t controllerHandle, SteamControllerPad eTargetPad, ushort usDurationMicroSec, ushort usOffMicroSec, ushort unRepeat, uint nFlags) { }

	internal void TriggerVibration(ControllerHandle_t controllerHandle, ushort usLeftSpeed, ushort usRightSpeed) { }

}

