namespace UnityEngine.NVIDIA;

public class GraphicsDevice
{
	private static string s_DefaultProjectID; //Field offset: 0x0
	private static string s_DefaultAppDir; //Field offset: 0x8
	private static GraphicsDevice sGraphicsDeviceInstance; //Field offset: 0x10
	private InitDeviceContext m_InitDeviceContext; //Field offset: 0x10
	private Stack<DLSSContext> s_ContextObjectPool; //Field offset: 0x18

	public static GraphicsDevice device
	{
		 get { } //Length: 84
	}

	public static uint version
	{
		 get { } //Length: 155
	}

	private static GraphicsDevice() { }

	private GraphicsDevice(string projectId, string engineVersion, string appDir) { }

	public GraphicsDeviceDebugView CreateDebugView() { }

	internal uint CreateDebugViewId() { }

	public DLSSContext CreateFeature(CommandBuffer cmd, in DLSSCommandInitializationData initSettings) { }

	public static GraphicsDevice CreateGraphicsDevice(string projectID) { }

	public static GraphicsDevice CreateGraphicsDevice() { }

	private static int CreateSetTextureUserData(int featureId, int textureSlot, bool clearTextureTable) { }

	public void DeleteDebugView(GraphicsDeviceDebugView debugView) { }

	internal void DeleteDebugViewId(uint debugViewId) { }

	public void DestroyFeature(CommandBuffer cmd, DLSSContext dlssContext) { }

	public void ExecuteDLSS(CommandBuffer cmd, DLSSContext dlssContext, in DLSSTextureTable textures) { }

	protected virtual void Finalize() { }

	public static GraphicsDevice get_device() { }

	public static uint get_version() { }

	internal GraphicsDeviceDebugInfo GetDebugInfo(uint debugViewId) { }

	public bool GetOptimalSettings(uint targetWidth, uint targetHeight, DLSSQuality quality, out OptimalDLSSSettingsData optimalSettings) { }

	private bool Initialize() { }

	private void InsertEventCall(CommandBuffer cmd, PluginEvent pluginEvent, IntPtr ptr) { }

	private static GraphicsDevice InternalCreate(string appIdOrProjectId, string engineVersion, string appDir) { }

	public bool IsFeatureAvailable(GraphicsDeviceFeature featureID) { }

	private static uint NVUP_CreateDebugView() { }

	private static uint NVUP_CreateFeatureSlot() { }

	private static void NVUP_DeleteDebugView(uint debugViewId) { }

	private static int NVUP_GetBaseEventId() { }

	private static uint NVUP_GetDeviceVersion() { }

	private static void NVUP_GetGraphicsDeviceDebugInfo(uint debugViewId, out GraphicsDeviceDebugInfo data) { }

	private static bool NVUP_GetOptimalSettings(uint inTargetWidth, uint inTargetHeight, DLSSQuality inPerfVQuality, out OptimalDLSSSettingsData data) { }

	private static IntPtr NVUP_GetRenderEventCallback() { }

	private static IntPtr NVUP_GetSetTextureEventCallback() { }

	private static bool NVUP_InitApi(IntPtr initData) { }

	private static bool NVUP_IsFeatureAvailable(GraphicsDeviceFeature featureID) { }

	private static void NVUP_ShutdownApi() { }

	private void SetTexture(CommandBuffer cmd, DLSSContext dlssContext, Textures textureSlot, Texture texture, bool clearTextureTable = false) { }

	private void Shutdown() { }

	public void UpdateDebugView(GraphicsDeviceDebugView debugView) { }

}

