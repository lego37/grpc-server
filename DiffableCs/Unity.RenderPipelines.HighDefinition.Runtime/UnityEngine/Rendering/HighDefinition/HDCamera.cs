namespace UnityEngine.Rendering.HighDefinition;

[DebuggerDisplay("({camera.name})")]
public class HDCamera
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<ExecuteCaptureActionsPassData> <>9__272_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <ExecuteCaptureActions>b__272_0(ExecuteCaptureActionsPassData data, RenderGraphContext ctx) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public Func<String, Int32, RTHandleSystem, RTHandle> allocator; //Field offset: 0x10
		public HDCamera <>4__this; //Field offset: 0x18

		public <>c__DisplayClass50_0() { }

		internal RTHandle <AllocHistoryFrameRT>b__0(RTHandleSystem rts, int i) { }

	}

	public struct CustomHistoryAllocator
	{
		private Vector2 scaleFactor; //Field offset: 0x0
		private GraphicsFormat format; //Field offset: 0x8
		private string name; //Field offset: 0x10

		public CustomHistoryAllocator(Vector2 scaleFactor, GraphicsFormat format, string name) { }

		public RTHandle Allocator(string id, int frameIndex, RTHandleSystem rtHandleSystem) { }

	}

	public struct DynamicResolutionRequest
	{
		public bool enabled; //Field offset: 0x0
		public bool cameraRequested; //Field offset: 0x1
		public bool hardwareEnabled; //Field offset: 0x2
		public DynamicResUpscaleFilter filter; //Field offset: 0x3

	}

	private class ExecuteCaptureActionsPassData
	{
		public TextureHandle input; //Field offset: 0x10
		public TextureHandle tempTexture; //Field offset: 0x18
		public IEnumerator<Action`2<RenderTargetIdentifier, CommandBuffer>> recorderCaptureActions; //Field offset: 0x20
		public Vector2 viewportScale; //Field offset: 0x28
		public Material blitMaterial; //Field offset: 0x30
		public Rect viewportSize; //Field offset: 0x38

		public ExecuteCaptureActionsPassData() { }

	}

	private struct ExposureGpuReadbackRequest
	{
		public bool isDeExposure; //Field offset: 0x0
		public AsyncGPUReadbackRequest request; //Field offset: 0x8

	}

	public struct ExposureTextures
	{
		public bool useCurrentCamera; //Field offset: 0x0
		public RTHandle parent; //Field offset: 0x8
		public RTHandle current; //Field offset: 0x10
		public RTHandle previous; //Field offset: 0x18
		public bool useFetchedExposure; //Field offset: 0x20
		public float fetchedGpuExposure; //Field offset: 0x24

		public void clear() { }

	}

	public enum HistoryEffectFlags
	{
		FullResolution = 1,
		RayTraced = 2,
		ExposureControl = 4,
		CustomBit0 = 8,
		CustomBit1 = 16,
		CustomBit2 = 32,
		CustomBit3 = 64,
		CustomBit4 = 128,
	}

	public enum HistoryEffectSlot
	{
		GlobalIllumination0 = 0,
		GlobalIllumination1 = 1,
		RayTracedReflections = 2,
		VolumetricClouds = 3,
		RayTracedAmbientOcclusion = 4,
		Count = 5,
	}

	public struct HistoryEffectValidity
	{
		public int frameCount; //Field offset: 0x0
		public int flagMask; //Field offset: 0x4

	}

	public struct ShadowHistoryUsage
	{
		public int lightInstanceID; //Field offset: 0x0
		public uint frameCount; //Field offset: 0x4
		public GPULightType lightType; //Field offset: 0x8
		public Matrix4x4 transform; //Field offset: 0xC

	}

	internal struct ViewConstants
	{
		public Matrix4x4 viewMatrix; //Field offset: 0x0
		public Matrix4x4 invViewMatrix; //Field offset: 0x40
		public Matrix4x4 projMatrix; //Field offset: 0x80
		public Matrix4x4 invProjMatrix; //Field offset: 0xC0
		public Matrix4x4 viewProjMatrix; //Field offset: 0x100
		public Matrix4x4 invViewProjMatrix; //Field offset: 0x140
		public Matrix4x4 nonJitteredViewProjMatrix; //Field offset: 0x180
		public Matrix4x4 prevViewMatrix; //Field offset: 0x1C0
		public Matrix4x4 prevViewProjMatrix; //Field offset: 0x200
		public Matrix4x4 prevInvViewProjMatrix; //Field offset: 0x240
		public Matrix4x4 prevViewProjMatrixNoCameraTrans; //Field offset: 0x280
		public Matrix4x4 pixelCoordToViewDirWS; //Field offset: 0x2C0
		internal Matrix4x4 viewProjectionNoCameraTrans; //Field offset: 0x300
		public Vector3 worldSpaceCameraPos; //Field offset: 0x340
		internal float pad0; //Field offset: 0x34C
		public Vector3 worldSpaceCameraPosViewOffset; //Field offset: 0x350
		internal float pad1; //Field offset: 0x35C
		public Vector3 prevWorldSpaceCameraPos; //Field offset: 0x360
		internal float pad2; //Field offset: 0x36C

	}

	public struct VolumetricCloudsAnimationData
	{
		public float lastTime; //Field offset: 0x0
		public Vector2 cloudOffset; //Field offset: 0x4
		public float verticalShapeOffset; //Field offset: 0xC
		public float verticalErosionOffset; //Field offset: 0x10

	}

	private static Dictionary<ValueTuple`2<Camera, Int32>, HDCamera> s_Cameras; //Field offset: 0x0
	private static List<ValueTuple`2<Camera, Int32>> s_Cleanup; //Field offset: 0x8
	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0x10
	public Vector4 screenSize; //Field offset: 0x18
	public Frustum frustum; //Field offset: 0x28
	public Camera camera; //Field offset: 0x38
	public Vector4 taaJitter; //Field offset: 0x40
	public ViewConstants mainViewConstants; //Field offset: 0x50
	public bool colorPyramidHistoryIsValid; //Field offset: 0x3C0
	public bool volumetricHistoryIsValid; //Field offset: 0x3C1
	internal int volumetricValidFrames; //Field offset: 0x3C4
	internal int colorPyramidHistoryValidFrames; //Field offset: 0x3C8
	internal float intermediateDownscaling; //Field offset: 0x3CC
	internal bool volumetricCloudsFullscaleHistory; //Field offset: 0x3D0
	[CompilerGenerated]
	private int <actualWidth>k__BackingField; //Field offset: 0x3D4
	[CompilerGenerated]
	private int <actualHeight>k__BackingField; //Field offset: 0x3D8
	[CompilerGenerated]
	private MSAASamples <msaaSamples>k__BackingField; //Field offset: 0x3DC
	[CompilerGenerated]
	private FrameSettings <frameSettings>k__BackingField; //Field offset: 0x3E0
	[CompilerGenerated]
	private VolumeStack <volumeStack>k__BackingField; //Field offset: 0x420
	public float time; //Field offset: 0x428
	internal bool dofHistoryIsValid; //Field offset: 0x42C
	internal bool previousFrameWasTAAUpsampled; //Field offset: 0x42D
	public RayTracingAccelerationStructure rayTracingAccelerationStructure; //Field offset: 0x430
	public bool transformsDirty; //Field offset: 0x438
	public bool materialsDirty; //Field offset: 0x439
	internal Vector4[] frustumPlaneEquations; //Field offset: 0x440
	internal int taaFrameIndex; //Field offset: 0x448
	internal float taaSharpenStrength; //Field offset: 0x44C
	internal float taaHistorySharpening; //Field offset: 0x450
	internal float taaAntiFlicker; //Field offset: 0x454
	internal float taaMotionVectorRejection; //Field offset: 0x458
	internal float taaBaseBlendFactor; //Field offset: 0x45C
	internal float taaJitterScale; //Field offset: 0x460
	internal bool taaAntiRinging; //Field offset: 0x464
	internal Vector4 zBufferParams; //Field offset: 0x468
	internal Vector4 unity_OrthoParams; //Field offset: 0x478
	internal Vector4 projectionParams; //Field offset: 0x488
	internal Vector4 screenParams; //Field offset: 0x498
	internal int volumeLayerMask; //Field offset: 0x4A8
	internal Transform volumeAnchor; //Field offset: 0x4B0
	internal Rect finalViewport; //Field offset: 0x4B8
	internal Rect prevFinalViewport; //Field offset: 0x4C8
	internal int colorPyramidHistoryMipCount; //Field offset: 0x4D8
	internal VBufferParameters[] vBufferParams; //Field offset: 0x4E0
	internal RTHandle[] volumetricHistoryBuffers; //Field offset: 0x4E8
	internal uint cameraFrameCount; //Field offset: 0x4F0
	internal bool animateMaterials; //Field offset: 0x4F4
	internal float lastTime; //Field offset: 0x4F8
	private Camera m_parentCamera; //Field offset: 0x500
	private Vector2 m_LowResHWDRSFactor; //Field offset: 0x508
	internal float lowResScale; //Field offset: 0x510
	internal float historyLowResScale; //Field offset: 0x514
	internal float lowResScaleForScreenSpaceLighting; //Field offset: 0x518
	internal float historyLowResScaleForScreenSpaceLighting; //Field offset: 0x51C
	private Vector4 m_PostProcessScreenSize; //Field offset: 0x520
	private Vector4 m_PostProcessRTScales; //Field offset: 0x530
	private Vector4 m_PostProcessRTScalesHistory; //Field offset: 0x540
	private Vector2Int m_PostProcessRTHistoryMaxReference; //Field offset: 0x550
	internal ShadowHistoryUsage[] shadowHistoryUsage; //Field offset: 0x558
	internal HistoryEffectValidity[] historyEffectUsage; //Field offset: 0x560
	internal bool realtimeReflectionProbe; //Field offset: 0x568
	internal SkyUpdateContext m_LightingOverrideSky; //Field offset: 0x570
	internal bool isPersistent; //Field offset: 0x578
	internal PackedMipChainInfo m_DepthBufferMipChainInfo; //Field offset: 0x580
	[CompilerGenerated]
	private SkyUpdateContext <visualSky>k__BackingField; //Field offset: 0x5B8
	[CompilerGenerated]
	private SkyUpdateContext <lightingSky>k__BackingField; //Field offset: 0x5C0
	[CompilerGenerated]
	private SkyAmbientMode <skyAmbientMode>k__BackingField; //Field offset: 0x5C8
	[CompilerGenerated]
	private XRPass <xr>k__BackingField; //Field offset: 0x5D0
	[CompilerGenerated]
	private float <globalMipBias>k__BackingField; //Field offset: 0x5D8
	[CompilerGenerated]
	private float <animateMaterialsTime>k__BackingField; //Field offset: 0x5DC
	[CompilerGenerated]
	private float <animateMaterialsTimeLast>k__BackingField; //Field offset: 0x5E0
	[CompilerGenerated]
	private bool <isFirstFrame>k__BackingField; //Field offset: 0x5E4
	private ClearColorMode m_PreviousClearColorMode; //Field offset: 0x5E8
	private float m_GpuExposureValue; //Field offset: 0x5EC
	private float m_GpuDeExposureValue; //Field offset: 0x5F0
	private Queue<ExposureGpuReadbackRequest> m_ExposureAsyncRequest; //Field offset: 0x5F8
	private bool m_ExposureControlFS; //Field offset: 0x600
	private ExposureTextures m_ExposureTextures; //Field offset: 0x608
	[CompilerGenerated]
	private AntialiasingMode <antialiasing>k__BackingField; //Field offset: 0x630
	[CompilerGenerated]
	private SMAAQualityLevel <SMAAQuality>k__BackingField; //Field offset: 0x634
	[CompilerGenerated]
	private TAAQualityLevel <TAAQuality>k__BackingField; //Field offset: 0x638
	internal bool resetPostProcessingHistory; //Field offset: 0x63C
	internal bool didResetPostProcessingHistoryInLastFrame; //Field offset: 0x63D
	[CompilerGenerated]
	private DynamicResolutionRequest <DynResRequest>k__BackingField; //Field offset: 0x63E
	private HDAdditionalCameraData m_AdditionalCameraData; //Field offset: 0x648
	private BufferedRTHandleSystem m_HistoryRTSystem; //Field offset: 0x650
	private int m_HistoryViewCount; //Field offset: 0x658
	private int m_NumVolumetricBuffersAllocated; //Field offset: 0x65C
	private float m_AmbientOcclusionResolutionScale; //Field offset: 0x660
	private float m_ScreenSpaceAccumulationResolutionScale; //Field offset: 0x664
	private Dictionary<AOVRequestData, BufferedRTHandleSystem> m_AOVHistoryRTSystem; //Field offset: 0x668
	public ScreenSpaceReflectionAlgorithm currentSSRAlgorithm; //Field offset: 0x670
	internal ViewConstants[] m_XRViewConstants; //Field offset: 0x678
	private IEnumerator<Action`2<RenderTargetIdentifier, CommandBuffer>> m_RecorderCaptureActions; //Field offset: 0x680
	private int m_RecorderTempRT; //Field offset: 0x688
	private MaterialPropertyBlock m_RecorderPropertyBlock; //Field offset: 0x690
	private Nullable<Rect> m_OverridePixelRect; //Field offset: 0x698
	private UpsamplerScheduleType m_PrevUpsamplerSchedule; //Field offset: 0x6AC

	public private int actualHeight
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private int actualWidth
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool allowDeepLearningSuperSampling
	{
		internal get { } //Length: 242
	}

	internal bool allowDynamicResolution
	{
		internal get { } //Length: 242
	}

	internal float animateMaterialsTime
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		internal set { } //Length: 9
	}

	internal float animateMaterialsTimeLast
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		internal set { } //Length: 9
	}

	internal AntialiasingMode antialiasing
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal IEnumerable<AOVRequestData> aovRequests
	{
		internal get { } //Length: 555
	}

	internal Color backgroundColorHDR
	{
		internal get { } //Length: 361
	}

	internal bool canDoDynamicResolution
	{
		internal get { } //Length: 96
	}

	internal ClearColorMode clearColorMode
	{
		internal get { } //Length: 408
	}

	internal bool clearDepth
	{
		internal get { } //Length: 316
	}

	internal ExposureTextures currentExposureTextures
	{
		internal get { } //Length: 38
	}

	internal uint deepLearningSuperSamplingQuality
	{
		internal get { } //Length: 241
	}

	internal float deepLearningSuperSamplingSharpening
	{
		internal get { } //Length: 244
	}

	internal bool deepLearningSuperSamplingUseCustomAttributes
	{
		internal get { } //Length: 242
	}

	internal bool deepLearningSuperSamplingUseCustomQualitySettings
	{
		internal get { } //Length: 242
	}

	internal bool deepLearningSuperSamplingUseOptimalSettings
	{
		internal get { } //Length: 242
	}

	internal float deltaTime
	{
		internal get { } //Length: 17
	}

	internal PackedMipChainInfo depthBufferMipChainInfo
	{
		internal get { } //Length: 8
	}

	internal Vector2Int depthMipChainSize
	{
		internal get { } //Length: 8
	}

	internal bool dithering
	{
		internal get { } //Length: 239
	}

	internal DynamicResolutionRequest DynResRequest
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal bool exposureControlFS
	{
		internal get { } //Length: 8
	}

	internal GameObject exposureTarget
	{
		internal get { } //Length: 242
	}

	internal FlipYMode flipYMode
	{
		internal get { } //Length: 241
	}

	public private FrameSettings frameSettings
	{
		[CompilerGenerated]
		 get { } //Length: 47
		[CompilerGenerated]
		private set { } //Length: 44
	}

	internal bool fsrOverrideSharpness
	{
		internal get { } //Length: 242
	}

	internal float fsrSharpness
	{
		internal get { } //Length: 249
	}

	internal float globalMipBias
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		internal set { } //Length: 9
	}

	internal bool hasCaptureActions
	{
		internal get { } //Length: 12
	}

	public RTHandleProperties historyRTHandleProperties
	{
		 get { } //Length: 61
	}

	internal bool isFirstFrame
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool isLowResScaleHalf
	{
		internal get { } //Length: 25
	}

	internal bool isMainGameView
	{
		internal get { } //Length: 400
	}

	internal SkyUpdateContext lightingSky
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal Vector2 lowResDrsFactor
	{
		internal get { } //Length: 444
	}

	internal Rect lowResViewport
	{
		internal get { } //Length: 119
	}

	public bool msaaEnabled
	{
		 get { } //Length: 11
	}

	public private MSAASamples msaaSamples
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private string name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal Matrix4x4 nonObliqueProjMatrix
	{
		internal get { } //Length: 322
	}

	internal Camera parentCamera
	{
		internal get { } //Length: 8
	}

	internal Vector2Int postProcessRTHistoryMaxReference
	{
		internal get { } //Length: 8
	}

	internal Vector2 postProcessRTScales
	{
		internal get { } //Length: 25
	}

	internal Vector4 postProcessRTScalesHistory
	{
		internal get { } //Length: 14
	}

	public Vector4 postProcessScreenSize
	{
		 get { } //Length: 14
	}

	internal LayerMask probeLayerMask
	{
		internal get { } //Length: 244
	}

	internal float probeRangeCompressionFactor
	{
		internal get { } //Length: 249
	}

	internal ProfilingSampler profilingSampler
	{
		internal get { } //Length: 94
	}

	internal SkyAmbientMode skyAmbientMode
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal SMAAQualityLevel SMAAQuality
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool stopNaNs
	{
		internal get { } //Length: 239
	}

	internal TAAQualityLevel TAAQuality
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal int viewCount
	{
		internal get { } //Length: 143
	}

	internal SkyUpdateContext visualSky
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private VolumeStack volumeStack
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal XRPass xr
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private static HDCamera() { }

	internal HDCamera(Camera cam) { }

	[CompilerGenerated]
	internal static RTHandle <SetupExposureTextures>g__Allocator|188_0(string id, int frameIndex, RTHandleSystem rtHandleSystem) { }

	internal bool AllocateAmbientOcclusionHistoryBuffer(float scaleFactor) { }

	internal void AllocateScreenSpaceAccumulationHistoryBuffer(float scaleFactor) { }

	public RTHandle AllocHistoryFrameRT(int id, Func<String, Int32, RTHandleSystem, RTHandle> allocator, int bufferCount) { }

	internal void BeginRender(CommandBuffer cmd) { }

	internal void BindHistoryRTHandleSystem(BufferedRTHandleSystem historyRTSystem) { }

	private static Vector2 CalculateLowResHWDrsFactor(Vector2Int scaledSize, DynamicResolutionHandler resolutionHandler, float lowResFactor) { }

	internal bool CameraIsSceneFiltering() { }

	internal static void CleanUnused() { }

	internal static void ClearAll() { }

	private Matrix4x4 ComputePixelCoordToWorldSpaceViewDirectionMatrix(ViewConstants viewConstants, Vector4 resolution, float aspect = -1) { }

	private void Dispose() { }

	internal bool EffectHistoryValidity(HistoryEffectSlot slot, int flagMask) { }

	internal void ExecuteCaptureActions(RenderGraph renderGraph, TextureHandle input) { }

	[CompilerGenerated]
	public int get_actualHeight() { }

	[CompilerGenerated]
	public int get_actualWidth() { }

	internal bool get_allowDeepLearningSuperSampling() { }

	internal bool get_allowDynamicResolution() { }

	[CompilerGenerated]
	internal float get_animateMaterialsTime() { }

	[CompilerGenerated]
	internal float get_animateMaterialsTimeLast() { }

	[CompilerGenerated]
	internal AntialiasingMode get_antialiasing() { }

	internal IEnumerable<AOVRequestData> get_aovRequests() { }

	internal Color get_backgroundColorHDR() { }

	internal bool get_canDoDynamicResolution() { }

	internal ClearColorMode get_clearColorMode() { }

	internal bool get_clearDepth() { }

	internal ExposureTextures get_currentExposureTextures() { }

	internal uint get_deepLearningSuperSamplingQuality() { }

	internal float get_deepLearningSuperSamplingSharpening() { }

	internal bool get_deepLearningSuperSamplingUseCustomAttributes() { }

	internal bool get_deepLearningSuperSamplingUseCustomQualitySettings() { }

	internal bool get_deepLearningSuperSamplingUseOptimalSettings() { }

	internal float get_deltaTime() { }

	internal PackedMipChainInfo get_depthBufferMipChainInfo() { }

	internal Vector2Int get_depthMipChainSize() { }

	internal bool get_dithering() { }

	[CompilerGenerated]
	internal DynamicResolutionRequest get_DynResRequest() { }

	internal bool get_exposureControlFS() { }

	internal GameObject get_exposureTarget() { }

	internal FlipYMode get_flipYMode() { }

	[CompilerGenerated]
	public FrameSettings get_frameSettings() { }

	internal bool get_fsrOverrideSharpness() { }

	internal float get_fsrSharpness() { }

	[CompilerGenerated]
	internal float get_globalMipBias() { }

	internal bool get_hasCaptureActions() { }

	public RTHandleProperties get_historyRTHandleProperties() { }

	[CompilerGenerated]
	internal bool get_isFirstFrame() { }

	internal bool get_isLowResScaleHalf() { }

	internal bool get_isMainGameView() { }

	[CompilerGenerated]
	internal SkyUpdateContext get_lightingSky() { }

	internal Vector2 get_lowResDrsFactor() { }

	internal Rect get_lowResViewport() { }

	public bool get_msaaEnabled() { }

	[CompilerGenerated]
	public MSAASamples get_msaaSamples() { }

	[CompilerGenerated]
	public string get_name() { }

	internal Matrix4x4 get_nonObliqueProjMatrix() { }

	internal Camera get_parentCamera() { }

	internal Vector2Int get_postProcessRTHistoryMaxReference() { }

	internal Vector2 get_postProcessRTScales() { }

	internal Vector4 get_postProcessRTScalesHistory() { }

	public Vector4 get_postProcessScreenSize() { }

	internal LayerMask get_probeLayerMask() { }

	internal float get_probeRangeCompressionFactor() { }

	internal ProfilingSampler get_profilingSampler() { }

	[CompilerGenerated]
	internal SkyAmbientMode get_skyAmbientMode() { }

	[CompilerGenerated]
	internal SMAAQualityLevel get_SMAAQuality() { }

	internal bool get_stopNaNs() { }

	[CompilerGenerated]
	internal TAAQualityLevel get_TAAQuality() { }

	internal int get_viewCount() { }

	[CompilerGenerated]
	internal SkyUpdateContext get_visualSky() { }

	[CompilerGenerated]
	public VolumeStack get_volumeStack() { }

	[CompilerGenerated]
	internal XRPass get_xr() { }

	internal uint GetCameraFrameCount() { }

	public RTHandle GetCurrentFrameRT(int id) { }

	internal BufferedRTHandleSystem GetHistoryRTHandleSystem(AOVRequestData aovRequest) { }

	internal BufferedRTHandleSystem GetHistoryRTHandleSystem() { }

	internal Matrix4x4 GetJitteredProjectionMatrix(Matrix4x4 origProj) { }

	public static HDCamera GetOrCreate(Camera camera, int xrMultipassId = 0) { }

	internal void GetPixelCoordToViewDirWS(Vector4 resolution, float aspect, ref Matrix4x4[] transforms) { }

	private Rect GetPixelRect() { }

	public RTHandle GetPreviousFrameRT(int id) { }

	internal static int GetSceneViewLayerMaskFallback() { }

	private void GetXrViewParameters(int xrViewIndex, out Matrix4x4 proj, out Matrix4x4 view, out Vector3 cameraPosition) { }

	internal float GpuDeExposureValue() { }

	internal float GpuExposureValue() { }

	private static RTHandle HistoryBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	internal bool IsDLSSEnabled() { }

	internal bool IsPathTracingEnabled() { }

	internal bool IsSSGIEnabled() { }

	internal bool IsSSREnabled(bool transparent = false) { }

	internal bool IsTAAUEnabled() { }

	internal bool IsVolumetricReprojectionEnabled() { }

	internal void OverridePixelRect(Rect newPixelRect) { }

	internal void PropagateEffectHistoryValidity(HistoryEffectSlot slot, int flagMask) { }

	internal void PropagateShadowHistory(HDAdditionalLightData lightData, int screenSpaceShadowIndex, GPULightType lightType) { }

	private void PumpReadbackQueue() { }

	internal void PushBuiltinShaderConstantsXR(CommandBuffer cmd) { }

	private void ReleaseHistoryBuffer() { }

	internal void ReleaseHistoryFrameRT(int id) { }

	internal void RequestDynamicResolution(bool cameraRequestedDynamicRes, DynamicResolutionHandler dynResHandler) { }

	internal void RequestGpuDeExposureValue(RTHandle exposureTexture) { }

	internal void RequestGpuExposureValue(RTHandle exposureTexture) { }

	private void RequestGpuTexelValue(RTHandle exposureTexture, bool isDeExposure) { }

	internal bool RequiresCameraJitter() { }

	public void Reset() { }

	internal static void ResetAllHistoryRTHandleSystems(int width, int height) { }

	internal void ResetPixelRect() { }

	[CompilerGenerated]
	private void set_actualHeight(int value) { }

	[CompilerGenerated]
	private void set_actualWidth(int value) { }

	[CompilerGenerated]
	internal void set_animateMaterialsTime(float value) { }

	[CompilerGenerated]
	internal void set_animateMaterialsTimeLast(float value) { }

	[CompilerGenerated]
	private void set_antialiasing(AntialiasingMode value) { }

	[CompilerGenerated]
	internal void set_DynResRequest(DynamicResolutionRequest value) { }

	[CompilerGenerated]
	private void set_frameSettings(FrameSettings value) { }

	[CompilerGenerated]
	internal void set_globalMipBias(float value) { }

	[CompilerGenerated]
	private void set_isFirstFrame(bool value) { }

	[CompilerGenerated]
	private void set_lightingSky(SkyUpdateContext value) { }

	[CompilerGenerated]
	private void set_msaaSamples(MSAASamples value) { }

	[CompilerGenerated]
	private void set_name(string value) { }

	[CompilerGenerated]
	private void set_skyAmbientMode(SkyAmbientMode value) { }

	[CompilerGenerated]
	private void set_SMAAQuality(SMAAQualityLevel value) { }

	[CompilerGenerated]
	private void set_TAAQuality(TAAQualityLevel value) { }

	[CompilerGenerated]
	private void set_visualSky(SkyUpdateContext value) { }

	[CompilerGenerated]
	private void set_volumeStack(VolumeStack value) { }

	[CompilerGenerated]
	private void set_xr(XRPass value) { }

	internal void SetParentCamera(HDCamera parentHdCam, bool useGpuFetchedExposure, float fetchedGpuExposure) { }

	internal void SetPostProcessHistorySizeAndReference(int width, int height, int referenceWidth, int referenceHeight) { }

	internal void SetPostProcessScreenSize(int width, int height) { }

	internal void SetReferenceSize() { }

	private void SetupCurrentMaterialQuality(CommandBuffer cmd) { }

	internal void SetupExposureTextures() { }

	internal void Update(FrameSettings currentFrameSettings, HDRenderPipeline hdrp, XRPass xrPass, bool allocateHistoryBuffers = true) { }

	private void UpdateAllViewConstants() { }

	private void UpdateAllViewConstants(bool jitterProjectionMatrix, bool updatePreviousFrameConstants) { }

	internal void UpdateAllViewConstants(bool jitterProjectionMatrix) { }

	private void UpdateAntialiasing() { }

	internal void UpdateCurrentSky(SkyManager skyManager) { }

	private void UpdateFrustum(in ViewConstants viewConstants) { }

	internal void UpdateScalesAndScreenSizesCB(ref ShaderVariablesGlobal cb) { }

	internal void UpdateShaderVariablesGlobalCB(ref ShaderVariablesGlobal cb, int frameCount) { }

	internal void UpdateShaderVariablesGlobalCB(ref ShaderVariablesGlobal cb) { }

	internal void UpdateShaderVariablesXRCB(ref ShaderVariablesXR cb) { }

	private void UpdateViewConstants(ref ViewConstants viewConstants, Matrix4x4 projMatrix, Matrix4x4 viewMatrix, Vector3 cameraPosition, bool jitterProjectionMatrix, bool updatePreviousFrameConstants) { }

	private void UpdateVolumeAndPhysicalParameters() { }

	internal UpsamplerScheduleType UpsampleSyncPoint() { }

	internal bool ValidShadowHistory(HDAdditionalLightData lightData, int screenSpaceShadowIndex, GPULightType lightType) { }

}

