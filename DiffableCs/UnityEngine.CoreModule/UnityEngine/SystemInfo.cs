namespace UnityEngine;

[NativeHeader("Runtime/Misc/SystemInfo.h")]
[NativeHeader("Runtime/Shaders/GraphicsCapsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/GraphicsFormatUtility.bindings.h")]
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
[NativeHeader("Runtime/Camera/RenderLoops/MotionVectorRenderLoop.h")]
[NativeHeader("Runtime/Input/GetInput.h")]
public sealed class SystemInfo
{

	[NativeProperty]
	public static float batteryLevel
	{
		 get { } //Length: 69
	}

	public static BatteryStatus batteryStatus
	{
		 get { } //Length: 69
	}

	public static string deviceModel
	{
		 get { } //Length: 69
	}

	public static DeviceType deviceType
	{
		 get { } //Length: 69
	}

	public static string deviceUniqueIdentifier
	{
		 get { } //Length: 69
	}

	public static FoveatedRenderingCaps foveatedRenderingCaps
	{
		 get { } //Length: 69
	}

	public static int graphicsDeviceID
	{
		 get { } //Length: 69
	}

	public static string graphicsDeviceName
	{
		 get { } //Length: 69
	}

	public static GraphicsDeviceType graphicsDeviceType
	{
		 get { } //Length: 69
	}

	public static string graphicsDeviceVendor
	{
		 get { } //Length: 69
	}

	public static int graphicsDeviceVendorID
	{
		 get { } //Length: 69
	}

	public static string graphicsDeviceVersion
	{
		 get { } //Length: 69
	}

	public static int graphicsMemorySize
	{
		 get { } //Length: 69
	}

	public static int graphicsShaderLevel
	{
		 get { } //Length: 69
	}

	public static bool graphicsUVStartsAtTop
	{
		 get { } //Length: 69
	}

	public static HDRDisplaySupportFlags hdrDisplaySupportFlags
	{
		 get { } //Length: 69
	}

	public static long maxGraphicsBufferSize
	{
		 get { } //Length: 69
	}

	internal static int maxRenderTextureSize
	{
		internal get { } //Length: 69
	}

	public static int maxTextureSize
	{
		 get { } //Length: 69
	}

	public static string operatingSystem
	{
		 get { } //Length: 69
	}

	public static OperatingSystemFamily operatingSystemFamily
	{
		 get { } //Length: 69
	}

	public static int processorCount
	{
		 get { } //Length: 69
	}

	public static int processorFrequency
	{
		 get { } //Length: 69
	}

	public static string processorType
	{
		 get { } //Length: 69
	}

	public static RenderingThreadingMode renderingThreadingMode
	{
		 get { } //Length: 69
	}

	public static int supportedRenderTargetCount
	{
		 get { } //Length: 69
	}

	public static bool supportsAsyncCompute
	{
		 get { } //Length: 69
	}

	public static bool supportsComputeShaders
	{
		 get { } //Length: 69
	}

	public static bool supportsGraphicsFence
	{
		 get { } //Length: 69
	}

	public static bool supportsGyroscope
	{
		 get { } //Length: 69
	}

	public static bool supportsIndirectArgumentsBuffer
	{
		 get { } //Length: 69
	}

	public static bool supportsInstancing
	{
		 get { } //Length: 69
	}

	public static bool supportsMultiview
	{
		 get { } //Length: 69
	}

	public static bool supportsRayTracing
	{
		 get { } //Length: 69
	}

	public static bool supportsRenderTargetArrayIndexFromVertexShader
	{
		 get { } //Length: 69
	}

	public static int systemMemorySize
	{
		 get { } //Length: 69
	}

	public static bool usesReversedZBuffer
	{
		 get { } //Length: 69
	}

	public static float get_batteryLevel() { }

	public static BatteryStatus get_batteryStatus() { }

	public static string get_deviceModel() { }

	public static DeviceType get_deviceType() { }

	public static string get_deviceUniqueIdentifier() { }

	public static FoveatedRenderingCaps get_foveatedRenderingCaps() { }

	public static int get_graphicsDeviceID() { }

	public static string get_graphicsDeviceName() { }

	public static GraphicsDeviceType get_graphicsDeviceType() { }

	public static string get_graphicsDeviceVendor() { }

	public static int get_graphicsDeviceVendorID() { }

	public static string get_graphicsDeviceVersion() { }

	public static int get_graphicsMemorySize() { }

	public static int get_graphicsShaderLevel() { }

	public static bool get_graphicsUVStartsAtTop() { }

	public static HDRDisplaySupportFlags get_hdrDisplaySupportFlags() { }

	public static long get_maxGraphicsBufferSize() { }

	internal static int get_maxRenderTextureSize() { }

	public static int get_maxTextureSize() { }

	public static string get_operatingSystem() { }

	public static OperatingSystemFamily get_operatingSystemFamily() { }

	public static int get_processorCount() { }

	public static int get_processorFrequency() { }

	public static string get_processorType() { }

	public static RenderingThreadingMode get_renderingThreadingMode() { }

	public static int get_supportedRenderTargetCount() { }

	public static bool get_supportsAsyncCompute() { }

	public static bool get_supportsComputeShaders() { }

	public static bool get_supportsGraphicsFence() { }

	public static bool get_supportsGyroscope() { }

	public static bool get_supportsIndirectArgumentsBuffer() { }

	public static bool get_supportsInstancing() { }

	public static bool get_supportsMultiview() { }

	public static bool get_supportsRayTracing() { }

	public static bool get_supportsRenderTargetArrayIndexFromVertexShader() { }

	public static int get_systemMemorySize() { }

	public static bool get_usesReversedZBuffer() { }

	[FreeFunction("systeminfo::GetBatteryLevel")]
	private static float GetBatteryLevel() { }

	[FreeFunction("systeminfo::GetBatteryStatus")]
	private static BatteryStatus GetBatteryStatus() { }

	[FreeFunction("ScriptingGraphicsCaps::GetCompatibleFormat")]
	public static GraphicsFormat GetCompatibleFormat(GraphicsFormat format, FormatUsage usage) { }

	[FreeFunction("systeminfo::GetDeviceModel")]
	private static string GetDeviceModel() { }

	[FreeFunction("systeminfo::GetDeviceType")]
	private static DeviceType GetDeviceType() { }

	[FreeFunction("systeminfo::GetDeviceUniqueIdentifier")]
	private static string GetDeviceUniqueIdentifier() { }

	[FreeFunction("ScriptingGraphicsCaps::GetFoveatedRenderingCaps")]
	private static FoveatedRenderingCaps GetFoveatedRenderingCaps() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceID")]
	private static int GetGraphicsDeviceID() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceName")]
	private static string GetGraphicsDeviceName() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceType")]
	private static GraphicsDeviceType GetGraphicsDeviceType() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendor")]
	private static string GetGraphicsDeviceVendor() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendorID")]
	private static int GetGraphicsDeviceVendorID() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVersion")]
	private static string GetGraphicsDeviceVersion() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsFormat")]
	public static GraphicsFormat GetGraphicsFormat(DefaultFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsMemorySize")]
	private static int GetGraphicsMemorySize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsShaderLevel")]
	private static int GetGraphicsShaderLevel() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsUVStartsAtTop")]
	private static bool GetGraphicsUVStartsAtTop() { }

	[FreeFunction("ScriptingGraphicsCaps::GetHDRDisplaySupportFlags")]
	private static HDRDisplaySupportFlags GetHDRDisplaySupportFlags() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxRenderTextureSize")]
	private static int GetMaxRenderTextureSize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxTextureSize")]
	private static int GetMaxTextureSize() { }

	[FreeFunction("systeminfo::GetOperatingSystem")]
	private static string GetOperatingSystem() { }

	[FreeFunction("systeminfo::GetOperatingSystemFamily")]
	private static OperatingSystemFamily GetOperatingSystemFamily() { }

	[FreeFunction("systeminfo::GetPhysicalMemoryMB")]
	private static int GetPhysicalMemoryMB() { }

	[FreeFunction("systeminfo::GetProcessorCount")]
	private static int GetProcessorCount() { }

	[FreeFunction("systeminfo::GetProcessorFrequencyMHz")]
	private static int GetProcessorFrequencyMHz() { }

	[FreeFunction("systeminfo::GetProcessorType")]
	private static string GetProcessorType() { }

	[FreeFunction("ScriptingGraphicsCaps::GetRenderingThreadingMode")]
	private static RenderingThreadingMode GetRenderingThreadingMode() { }

	[FreeFunction("ScriptingGraphicsCaps::IsFormatSupported")]
	public static bool IsFormatSupported(GraphicsFormat format, FormatUsage usage) { }

	[FreeFunction]
	private static bool IsGyroAvailable() { }

	private static bool IsValidEnumValue(Enum value) { }

	[FreeFunction("ScriptingGraphicsCaps::MaxGraphicsBufferSize")]
	private static long MaxGraphicsBufferSize() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportedRenderTargetCount")]
	private static int SupportedRenderTargetCount() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsAsyncCompute")]
	private static bool SupportsAsyncCompute() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsComputeShaders")]
	private static bool SupportsComputeShaders() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsGPUFence")]
	private static bool SupportsGPUFence() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsIndirectArgumentsBuffer")]
	private static bool SupportsIndirectArgumentsBuffer() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsInstancing")]
	private static bool SupportsInstancing() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultiview")]
	private static bool SupportsMultiview() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsRayTracing")]
	private static bool SupportsRayTracing() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsRenderTargetArrayIndexFromVertexShader")]
	private static bool SupportsRenderTargetArrayIndexFromVertexShader() { }

	public static bool SupportsTextureFormat(TextureFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsTextureFormat")]
	private static bool SupportsTextureFormatNative(TextureFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::UsesReversedZBuffer")]
	private static bool UsesReversedZBuffer() { }

}

