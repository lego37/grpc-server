namespace UnityEngine.Rendering.HighDefinition;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class HDAdditionalCameraData : MonoBehaviour, IFrameSettingsHistoryContainer, IDebugData, IAdditionalData, IVersionable<Version>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__110_0(HDAdditionalCameraData data) { }

		internal void <.cctor>b__110_1(HDAdditionalCameraData data) { }

		internal void <.cctor>b__110_2(HDAdditionalCameraData data) { }

		internal void <.cctor>b__110_3(HDAdditionalCameraData data) { }

		internal void <.cctor>b__110_4(HDAdditionalCameraData data) { }

		internal void <.cctor>b__110_5(HDAdditionalCameraData data) { }

		internal void <.cctor>b__110_6(HDAdditionalCameraData data) { }

	}

	internal enum AntialiasingMode
	{
		None = 0,
		FastApproximateAntialiasing = 1,
		TemporalAntialiasing = 2,
		SubpixelMorphologicalAntiAliasing = 3,
	}

	internal struct BufferAccess
	{
		internal BufferAccessType bufferAccess; //Field offset: 0x0

		public void RequestAccess(BufferAccessType flags) { }

		internal void Reset() { }

	}

	[Flags]
	internal enum BufferAccessType
	{
		Depth = 1,
		Normal = 2,
		Color = 4,
	}

	internal enum ClearColorMode
	{
		Sky = 0,
		Color = 1,
		None = 2,
	}

	internal enum FlipYMode
	{
		Automatic = 0,
		ForceFlipY = 1,
	}

	internal sealed class NonObliqueProjectionGetter : MulticastDelegate
	{

		public NonObliqueProjectionGetter(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Camera camera, AsyncCallback callback, object object) { }

		public override Matrix4x4 EndInvoke(IAsyncResult result) { }

		public override Matrix4x4 Invoke(Camera camera) { }

	}

	internal sealed class RequestAccessDelegate : MulticastDelegate
	{

		public RequestAccessDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ref BufferAccess bufferAccess, AsyncCallback callback, object object) { }

		public override void EndInvoke(ref BufferAccess bufferAccess, IAsyncResult result) { }

		public override void Invoke(ref BufferAccess bufferAccess) { }

	}

	internal enum SMAAQualityLevel
	{
		Low = 0,
		Medium = 1,
		High = 2,
	}

	internal enum TAAQualityLevel
	{
		Low = 0,
		Medium = 1,
		High = 2,
	}

	internal enum Version
	{
		None = 0,
		First = 1,
		SeparatePassThrough = 2,
		UpgradingFrameSettingsToStruct = 3,
		AddAfterPostProcessFrameSetting = 4,
		AddFrameSettingSpecularLighting = 5,
		AddReflectionSettings = 6,
		AddCustomPostprocessAndCustomPass = 7,
		UpdateMSAA = 8,
		UpdatePhysicalCameraPropertiesToCore = 9,
	}

	private static readonly MigrationDescription<Version, HDAdditionalCameraData> k_Migration; //Field offset: 0x0
	[ExcludeCopy]
	private Camera m_Camera; //Field offset: 0x20
	public ClearColorMode clearColorMode; //Field offset: 0x28
	[ColorUsage(True, True)]
	public Color backgroundColorHDR; //Field offset: 0x2C
	public bool clearDepth; //Field offset: 0x3C
	[Tooltip("LayerMask HDRP uses for Volume interpolation for this Camera.")]
	public LayerMask volumeLayerMask; //Field offset: 0x40
	public Transform volumeAnchorOverride; //Field offset: 0x48
	public AntialiasingMode antialiasing; //Field offset: 0x50
	public SMAAQualityLevel SMAAQuality; //Field offset: 0x54
	public bool dithering; //Field offset: 0x58
	public bool stopNaNs; //Field offset: 0x59
	[Range(0, 2)]
	public float taaSharpenStrength; //Field offset: 0x5C
	public TAAQualityLevel TAAQuality; //Field offset: 0x60
	[Range(0, 1)]
	public float taaHistorySharpening; //Field offset: 0x64
	[Range(0, 1)]
	public float taaAntiFlicker; //Field offset: 0x68
	[Range(0, 1)]
	public float taaMotionVectorRejection; //Field offset: 0x6C
	public bool taaAntiHistoryRinging; //Field offset: 0x70
	[Range(0.6, 0.95)]
	public float taaBaseBlendFactor; //Field offset: 0x74
	[Range(0.1, 1)]
	public float taaJitterScale; //Field offset: 0x78
	[Obsolete("Physical camera properties have been migrated to Camera.", False)]
	[ValueCopy]
	public HDPhysicalCamera physicalParameters; //Field offset: 0x7C
	public FlipYMode flipYMode; //Field offset: 0xA0
	public bool xrRendering; //Field offset: 0xA4
	[Tooltip("Skips rendering settings to directly render in fullscreen (Useful for video).")]
	public bool fullscreenPassthrough; //Field offset: 0xA5
	[Tooltip("Allows dynamic resolution on buffers linked to this camera.")]
	public bool allowDynamicResolution; //Field offset: 0xA6
	[Tooltip("Allows you to override the default settings for this camera.")]
	public bool customRenderingSettings; //Field offset: 0xA7
	public bool invertFaceCulling; //Field offset: 0xA8
	public LayerMask probeLayerMask; //Field offset: 0xAC
	public bool hasPersistentHistory; //Field offset: 0xB0
	public Vector4 screenSizeOverride; //Field offset: 0xB4
	public Vector4 screenCoordScaleBias; //Field offset: 0xC4
	[Tooltip("Allow NVIDIA Deep Learning Super Sampling (DLSS) on this camera")]
	public bool allowDeepLearningSuperSampling; //Field offset: 0xD4
	[Tooltip("If set to true, NVIDIA Deep Learning Super Sampling (DLSS) will utilize the Quality setting set on this camera instead of the one specified in the quality asset.")]
	public bool deepLearningSuperSamplingUseCustomQualitySettings; //Field offset: 0xD5
	[Tooltip("Selects a performance quality setting for NVIDIA Deep Learning Super Sampling (DLSS) for this camera of this project.")]
	public uint deepLearningSuperSamplingQuality; //Field offset: 0xD8
	[Tooltip("If set to true, NVIDIA Deep Learning Super Sampling (DLSS) will utilize the attributes (Optimal Settings and Sharpness) specified on this camera, instead of the ones specified in the quality asset of this project.")]
	public bool deepLearningSuperSamplingUseCustomAttributes; //Field offset: 0xDC
	[Tooltip("Sets the sharpness and scale automatically for NVIDIA Deep Learning Super Sampling (DLSS) for this camera, depending on the values of quality settings.")]
	public bool deepLearningSuperSamplingUseOptimalSettings; //Field offset: 0xDD
	[Range(0, 1)]
	[Tooltip("Sets the Sharpening value for NVIDIA Deep Learning Super Sampling (DLSS) for this camera.")]
	public float deepLearningSuperSamplingSharpening; //Field offset: 0xE0
	[ExcludeCopy]
	internal bool cameraCanRenderDLSS; //Field offset: 0xE4
	[Tooltip("If set to true, AMD FidelityFX Super Resolution (FSR) will utilize the sharpness setting set on this camera instead of the one specified in the quality asset.")]
	public bool fsrOverrideSharpness; //Field offset: 0xE5
	[Range(0, 1)]
	[Tooltip("Sets this camera's sharpness value for AMD FidelityFX Super Resolution 1.0 (FSR).")]
	public float fsrSharpness; //Field offset: 0xE8
	[CompilerGenerated]
	private Action<ScriptableRenderContext, HDCamera> customRender; //Field offset: 0xF0
	[CompilerGenerated]
	private RequestAccessDelegate requestGraphicsBuffer; //Field offset: 0xF8
	public GameObject exposureTarget; //Field offset: 0x100
	public float materialMipBias; //Field offset: 0x108
	internal float probeCustomFixedExposure; //Field offset: 0x10C
	[ExcludeCopy]
	internal float deExposureMultiplier; //Field offset: 0x110
	[FormerlySerializedAs("renderingPathCustomFrameSettings")]
	[SerializeField]
	private FrameSettings m_RenderingPathCustomFrameSettings; //Field offset: 0x118
	public FrameSettingsOverrideMask renderingPathCustomFrameSettingsOverrideMask; //Field offset: 0x158
	public FrameSettingsRenderType defaultFrameSettings; //Field offset: 0x168
	[ExcludeCopy]
	private FrameSettingsHistory m_RenderingPathHistory; //Field offset: 0x170
	[ExcludeCopy]
	internal ProfilingSampler profilingSampler; //Field offset: 0x250
	[ExcludeCopy]
	private AOVRequestDataCollection m_AOVRequestDataCollection; //Field offset: 0x258
	[ExcludeCopy]
	private bool m_IsDebugRegistered; //Field offset: 0x260
	[ExcludeCopy]
	private string m_CameraRegisterName; //Field offset: 0x268
	[CompilerGenerated]
	[ExcludeCopy]
	private bool <isEditorCameraPreview>k__BackingField; //Field offset: 0x270
	[ExcludeCopy]
	public NonObliqueProjectionGetter nonObliqueProjectionGetter; //Field offset: 0x278
	[ExcludeCopy]
	[FormerlySerializedAs("version")]
	[SerializeField]
	private Version m_Version; //Field offset: 0x280
	[ExcludeCopy]
	[FormerlySerializedAs("renderingPath")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private int m_ObsoleteRenderingPath; //Field offset: 0x284
	[ExcludeCopy]
	[FormerlySerializedAs("m_FrameSettings")]
	[FormerlySerializedAs("serializedFrameSettings")]
	[SerializeField]
	private ObsoleteFrameSettings m_ObsoleteFrameSettings; //Field offset: 0x288

	public event Action<ScriptableRenderContext, HDCamera> customRender
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event RequestAccessDelegate requestGraphicsBuffer
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public IEnumerable<AOVRequestData> aovRequests
	{
		 get { } //Length: 258
	}

	public bool hasCustomRender
	{
		 get { } //Length: 12
	}

	public internal bool isEditorCameraPreview
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public FrameSettings renderingPathCustomFrameSettings
	{
		 get { } //Length: 8
	}

	private override FrameSettings UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.frameSettings
	{
		private get { } //Length: 47
	}

	private override FrameSettingsHistory UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.frameSettingsHistory
	{
		private get { } //Length: 130
		private set { } //Length: 124
	}

	private override FrameSettingsOverrideMask UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.frameSettingsMask
	{
		private get { } //Length: 14
	}

	private override bool UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.hasCustomFrameSettings
	{
		private get { } //Length: 8
	}

	private override string UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.panelName
	{
		private get { } //Length: 8
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDAdditionalCameraData.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	private static HDAdditionalCameraData() { }

	public HDAdditionalCameraData() { }

	[CompilerGenerated]
	private void <UnityEngine.Rendering.IDebugData.GetReset>b__76_0() { }

	[CompilerGenerated]
	public void add_customRender(Action<ScriptableRenderContext, HDCamera> value) { }

	[CompilerGenerated]
	public void add_requestGraphicsBuffer(RequestAccessDelegate value) { }

	private void Awake() { }

	public void CopyTo(HDAdditionalCameraData data) { }

	internal void ExecuteCustomRender(ScriptableRenderContext renderContext, HDCamera hdCamera) { }

	public IEnumerable<AOVRequestData> get_aovRequests() { }

	public bool get_hasCustomRender() { }

	[CompilerGenerated]
	public bool get_isEditorCameraPreview() { }

	public FrameSettings get_renderingPathCustomFrameSettings() { }

	internal BufferAccessType GetBufferAccess() { }

	public RTHandle GetGraphicsBuffer(BufferAccessType type) { }

	public Matrix4x4 GetNonObliqueProjection(Camera camera) { }

	internal static void InitDefaultHDAdditionalCameraData(HDAdditionalCameraData cameraData) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void RegisterDebug() { }

	[CompilerGenerated]
	public void remove_customRender(Action<ScriptableRenderContext, HDCamera> value) { }

	[CompilerGenerated]
	public void remove_requestGraphicsBuffer(RequestAccessDelegate value) { }

	[CompilerGenerated]
	internal void set_isEditorCameraPreview(bool value) { }

	public void SetAOVRequests(AOVRequestDataCollection aovRequests) { }

	private override FrameSettings UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.get_frameSettings() { }

	private override FrameSettingsHistory UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.get_frameSettingsHistory() { }

	private override FrameSettingsOverrideMask UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.get_frameSettingsMask() { }

	private override bool UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.get_hasCustomFrameSettings() { }

	private override string UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.get_panelName() { }

	private override void UnityEngine.Rendering.HighDefinition.IFrameSettingsHistoryContainer.set_frameSettingsHistory(FrameSettingsHistory value) { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDAdditionalCameraData.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDAdditionalCameraData.Version>.set_version(Version value) { }

	private override Action UnityEngine.Rendering.IDebugData.GetReset() { }

	private void UnRegisterDebug() { }

	private void UpdateDebugCameraName() { }

}

