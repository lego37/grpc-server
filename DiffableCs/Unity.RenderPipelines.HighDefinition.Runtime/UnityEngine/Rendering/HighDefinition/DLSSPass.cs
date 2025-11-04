namespace UnityEngine.Rendering.HighDefinition;

internal class DLSSPass
{
	[CompilerGenerated]
	private struct <>c__DisplayClass3_0
	{
		public RenderGraph renderGraph; //Field offset: 0x0
		public RenderGraphBuilder builder; //Field offset: 0x8

	}

	internal struct CameraResources
	{
		internal ViewResources resources; //Field offset: 0x0
		internal bool copyToViews; //Field offset: 0x28
		internal ViewResources tmpView0; //Field offset: 0x30
		internal ViewResources tmpView1; //Field offset: 0x58

	}

	internal struct CameraResourcesHandles
	{
		internal ViewResourceHandles resources; //Field offset: 0x0
		internal bool copyToViews; //Field offset: 0x28
		internal ViewResourceHandles tmpView0; //Field offset: 0x2C
		internal ViewResourceHandles tmpView1; //Field offset: 0x54

	}

	private class CameraState
	{
		[CompilerGenerated]
		private struct <>c__DisplayClass17_0
		{
			public float preExposure; //Field offset: 0x0

		}

		private WeakReference<Camera> m_CamReference; //Field offset: 0x10
		private List<ViewState> m_Views; //Field offset: 0x18
		private GraphicsDevice m_Device; //Field offset: 0x20
		private PerformDynamicRes m_ScaleDelegate; //Field offset: 0x28
		[CompilerGenerated]
		private ulong <LastFrameId>k__BackingField; //Field offset: 0x30

		public ulong LastFrameId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public PerformDynamicRes ScaleDelegate
		{
			 get { } //Length: 5
		}

		public List<ViewState> ViewStates
		{
			 get { } //Length: 5
		}

		public CameraState() { }

		[CompilerGenerated]
		internal static void <SubmitCommands>g__RunPass|17_0(ViewState viewState, CommandBuffer cmdBuffer, in DlssViewData viewData, in ViewResources viewResources, ref <>c__DisplayClass17_0 unnamed_param_4) { }

		public void Cleanup(CommandBuffer cmdBuffer) { }

		public void ClearAutomaticSettings() { }

		[CompilerGenerated]
		public ulong get_LastFrameId() { }

		public PerformDynamicRes get_ScaleDelegate() { }

		public List<ViewState> get_ViewStates() { }

		public void Init(GraphicsDevice device, Camera camera) { }

		public bool IsAlive() { }

		private float ScaleFn() { }

		[CompilerGenerated]
		public void set_LastFrameId(ulong value) { }

		public void SubmitCommands(HDCamera camera, float preExposure, in DlssViewData viewData, in CameraResources camResources, CommandBuffer cmdBuffer) { }

	}

	private struct DlssViewData
	{
		public DLSSQuality perfQuality; //Field offset: 0x0
		public Resolution inputRes; //Field offset: 0x4
		public Resolution outputRes; //Field offset: 0xC
		public float sharpness; //Field offset: 0x14
		public float jitterX; //Field offset: 0x18
		public float jitterY; //Field offset: 0x1C
		public bool reset; //Field offset: 0x20

		public bool CanFitInput(in Resolution inputRect) { }

	}

	private struct OptimalSettingsRequest
	{
		public DLSSQuality quality; //Field offset: 0x0
		public Rect viewport; //Field offset: 0x4
		public OptimalDLSSSettingsData optimalSettings; //Field offset: 0x14

		public bool CanFit(Resolution rect) { }

	}

	internal struct Parameters
	{
		public bool resetHistory; //Field offset: 0x0
		public float preExposure; //Field offset: 0x4
		public HDCamera hdCamera; //Field offset: 0x8
		public GlobalDynamicResolutionSettings drsSettings; //Field offset: 0x10

	}

	private struct Resolution
	{
		public uint width; //Field offset: 0x0
		public uint height; //Field offset: 0x4

		public virtual bool Equals(object obj) { }

		public virtual int GetHashCode() { }

		public static bool op_Equality(Resolution a, Resolution b) { }

		public static bool op_Inequality(Resolution a, Resolution b) { }

	}

	internal struct ViewResourceHandles
	{
		public TextureHandle source; //Field offset: 0x0
		public TextureHandle output; //Field offset: 0x8
		public TextureHandle depth; //Field offset: 0x10
		public TextureHandle motionVectors; //Field offset: 0x18
		public TextureHandle biasColorMask; //Field offset: 0x20

		public void WriteResources(RenderGraphBuilder builder) { }

	}

	internal struct ViewResources
	{
		public Texture source; //Field offset: 0x0
		public Texture output; //Field offset: 0x8
		public Texture depth; //Field offset: 0x10
		public Texture motionVectors; //Field offset: 0x18
		public Texture biasColorMask; //Field offset: 0x20

	}

	private class ViewState
	{
		private DLSSContext m_DlssContext; //Field offset: 0x10
		private GraphicsDevice m_Device; //Field offset: 0x18
		private DlssViewData m_Data; //Field offset: 0x20
		private bool m_UsingOptimalSettings; //Field offset: 0x44
		private bool m_UseAutomaticSettings; //Field offset: 0x45
		private Resolution m_BackbufferRes; //Field offset: 0x48
		private OptimalSettingsRequest m_OptimalSettingsRequest; //Field offset: 0x50

		public DLSSContext DLSSContext
		{
			 get { } //Length: 5
		}

		public OptimalSettingsRequest OptimalSettingsRequestData
		{
			 get { } //Length: 27
		}

		public bool useAutomaticSettings
		{
			 get { } //Length: 5
		}

		public ViewState() { }

		public void Cleanup(CommandBuffer cmdBuffer) { }

		public void ClearAutomaticSettings() { }

		public DLSSContext get_DLSSContext() { }

		public OptimalSettingsRequest get_OptimalSettingsRequestData() { }

		public bool get_useAutomaticSettings() { }

		public void Init(GraphicsDevice device) { }

		public void RequestUseAutomaticSettings(bool useAutomaticSettings, DLSSQuality quality, Rect viewport, in OptimalDLSSSettingsData optimalSettings) { }

		private bool ShouldUseAutomaticSettings() { }

		public void SubmitDlssCommands(Texture source, Texture depth, Texture motionVectors, Texture biasColorMask, Texture output, float preExposure, CommandBuffer cmdBuffer) { }

		public void UpdateViewState(in DlssViewData viewData, CommandBuffer cmdBuffer) { }

	}

	private static uint s_ExpectedDeviceVersion; //Field offset: 0x0
	private static ulong sMaximumFrameExpiration; //Field offset: 0x8
	private Dictionary<Int32, CameraState> m_CameraStates; //Field offset: 0x10
	private List<Int32> m_InvalidCameraKeys; //Field offset: 0x18
	private CommandBuffer m_CommandBuffer; //Field offset: 0x20
	private ulong m_FrameId; //Field offset: 0x28
	private GraphicsDevice m_Device; //Field offset: 0x30

	private static DLSSPass() { }

	private DLSSPass(GraphicsDevice device) { }

	[CompilerGenerated]
	internal static void <CreateCameraResources>g__CreateCopyNoXR|3_1(in ViewResourceHandles input, out ViewResourceHandles newResources, ref <>c__DisplayClass3_0 unnamed_param_2) { }

	[CompilerGenerated]
	internal static TextureHandle <CreateCameraResources>g__GetTmpViewXrTex|3_0(in TextureHandle handle, ref <>c__DisplayClass3_0 unnamed_param_1) { }

	public void BeginFrame(HDCamera hdCamera) { }

	private void CleanupCameraStates() { }

	public static DLSSPass Create(HDRenderPipelineGlobalSettings pipelineSettings = null) { }

	public static CameraResourcesHandles CreateCameraResources(HDCamera camera, RenderGraph renderGraph, RenderGraphBuilder builder, in ViewResourceHandles resources) { }

	public static CameraResources GetCameraResources(in CameraResourcesHandles handles) { }

	public static ViewResources GetViewResources(in ViewResourceHandles handles) { }

	private bool HasCameraStateExpired(CameraState cameraState) { }

	private void InternalNVIDIABeginFrame(HDCamera hdCamera) { }

	private void InternalNVIDIARender(in Parameters parameters, CameraResources resources, CommandBuffer cmdBuffer) { }

	private void InternalNVIDIASetupDRSScaling(bool enableAutomaticSettings, Camera camera, XRPass xrPass, ref GlobalDynamicResolutionSettings dynamicResolutionSettings) { }

	private static bool IsOptimalSettingsValid(in OptimalDLSSSettingsData optimalSettings) { }

	private void ProcessInvalidCameras() { }

	public void Render(Parameters parameters, CameraResources resources, CommandBuffer cmdBuffer) { }

	public void SetupDRSScaling(bool enableAutomaticSettings, Camera camera, XRPass xrPass, ref GlobalDynamicResolutionSettings dynamicResolutionSettings) { }

	public static bool SetupFeature(HDRenderPipelineGlobalSettings pipelineSettings = null) { }

}

