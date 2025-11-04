namespace UnityEngine.Rendering.HighDefinition;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(Light))]
public class HDAdditionalLightData : MonoBehaviour, ISerializationCallbackReceiver, IAdditionalData, IVersionable<Version>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__532_0(HDAdditionalLightData data) { }

		internal void <.cctor>b__532_1(HDAdditionalLightData data) { }

		internal void <.cctor>b__532_2(HDAdditionalLightData data) { }

		internal void <.cctor>b__532_3(HDAdditionalLightData data) { }

		internal void <.cctor>b__532_4(HDAdditionalLightData data) { }

		internal void <.cctor>b__532_5(HDAdditionalLightData data) { }

		internal void <.cctor>b__532_6(HDAdditionalLightData data) { }

		internal void <.cctor>b__532_7(HDAdditionalLightData data) { }

		internal void <.cctor>b__532_8(HDAdditionalLightData data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass528_0
	{
		public LightUnit unit; //Field offset: 0x10

		public <>c__DisplayClass528_0() { }

		internal bool <IsValidLightUnitForType>b__0(LightUnit u) { }

	}

	internal sealed class CustomViewCallback : MulticastDelegate
	{

		public CustomViewCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Matrix4x4 lightLocalToWorldMatrix, AsyncCallback callback, object object) { }

		public override Matrix4x4 EndInvoke(IAsyncResult result) { }

		public override Matrix4x4 Invoke(Matrix4x4 lightLocalToWorldMatrix) { }

	}

	[Obsolete]
	private enum LightTypeExtent
	{
		Punctual = 0,
		Rectangle = 1,
		Tube = 2,
	}

	public enum PointLightHDType
	{
		Punctual = 0,
		Area = 1,
	}

	public static class ScalableSettings
	{

		public static IntScalableSetting ShadowResolutionArea(HDRenderPipelineAsset hdrp) { }

		public static IntScalableSetting ShadowResolutionDirectional(HDRenderPipelineAsset hdrp) { }

		public static IntScalableSetting ShadowResolutionPunctual(HDRenderPipelineAsset hdrp) { }

		public static BoolScalableSetting UseContactShadow(HDRenderPipelineAsset hdrp) { }

	}

	[Obsolete]
	private enum ShadowResolutionTier
	{
		Low = 0,
		Medium = 1,
		High = 2,
		VeryHigh = 3,
	}

	private enum Version
	{
		_Unused00 = 0,
		_Unused01 = 1,
		ShadowNearPlane = 2,
		LightLayer = 3,
		ShadowLayer = 4,
		_Unused02 = 5,
		ShadowResolution = 6,
		RemoveAdditionalShadowData = 7,
		AreaLightShapeTypeLogicIsolation = 8,
		PCSSUIUpdate = 9,
		MoveEmissionMesh = 10,
		EnableApplyRangeAttenuationOnBoxLight = 11,
	}

	internal const float k_MinLightSize = 0,01; //Field offset: 0x0
	internal static HashSet<HDAdditionalLightData> s_overlappingHDLights; //Field offset: 0x0
	internal const float k_MaxAreaLightShadowCone = 179; //Field offset: 0x0
	internal const float k_MinAreaLightShadowCone = 10; //Field offset: 0x0
	internal const float k_MaxSpotInnerPercent = 100; //Field offset: 0x0
	internal const float k_MinSpotInnerPercent = 0; //Field offset: 0x0
	internal const int k_MaxEvsmBlurPasses = 8; //Field offset: 0x0
	internal const int k_MinEvsmBlurPasses = 0; //Field offset: 0x0
	internal const float k_MaxEvsmVarianceBias = 0,001; //Field offset: 0x0
	internal const float k_MinEvsmVarianceBias = 0; //Field offset: 0x0
	internal const float k_MaxEvsmLightLeakBias = 1; //Field offset: 0x0
	internal const float k_MinEvsmLightLeakBias = 0; //Field offset: 0x0
	internal const float k_MaxEvsmExponent = 42; //Field offset: 0x0
	private const string k_EmissiveMeshViewerName = "EmissiveMeshViewer"; //Field offset: 0x0
	public const int k_DefaultShadowResolution = 512; //Field offset: 0x0
	public const float k_DefaultDirectionalLightIntensity = 3,1415927; //Field offset: 0x0
	public const float k_DefaultPunctualLightIntensity = 600; //Field offset: 0x0
	public const float k_DefaultAreaLightIntensity = 200; //Field offset: 0x0
	public const float k_MinSpotAngle = 1; //Field offset: 0x0
	public const float k_MaxSpotAngle = 179; //Field offset: 0x0
	internal const float k_MinEvsmExponent = 5; //Field offset: 0x0
	public const float k_MaxAspectRatio = 20; //Field offset: 0x0
	public const float k_MinViewBiasScale = 0; //Field offset: 0x0
	public const float k_MaxViewBiasScale = 15; //Field offset: 0x0
	public const float k_MinAreaWidth = 0,01; //Field offset: 0x0
	public const float k_MinAspectRatio = 0,05; //Field offset: 0x0
	private static readonly MigrationDescription<Version, HDAdditionalLightData> k_HDLightMigrationSteps; //Field offset: 0x8
	private static Dictionary<Int32, LightUnit[]> supportedLightTypeCache; //Field offset: 0x10
	[ExcludeCopy]
	internal HDLightRenderEntity lightEntity; //Field offset: 0x20
	[FormerlySerializedAs("displayLightIntensity")]
	[SerializeField]
	private float m_Intensity; //Field offset: 0x24
	[FormerlySerializedAs("enableSpotReflector")]
	[SerializeField]
	private bool m_EnableSpotReflector; //Field offset: 0x28
	[FormerlySerializedAs("luxAtDistance")]
	[SerializeField]
	private float m_LuxAtDistance; //Field offset: 0x2C
	[Range(0, 100)]
	[SerializeField]
	private float m_InnerSpotPercent; //Field offset: 0x30
	[Range(0, 100)]
	[SerializeField]
	private float m_SpotIESCutoffPercent; //Field offset: 0x34
	[FormerlySerializedAs("lightDimmer")]
	[Range(0, 16)]
	[SerializeField]
	private float m_LightDimmer; //Field offset: 0x38
	[FormerlySerializedAs("volumetricDimmer")]
	[Range(0, 16)]
	[SerializeField]
	private float m_VolumetricDimmer; //Field offset: 0x3C
	[FormerlySerializedAs("lightUnit")]
	[SerializeField]
	private LightUnit m_LightUnit; //Field offset: 0x40
	[FormerlySerializedAs("fadeDistance")]
	[SerializeField]
	private float m_FadeDistance; //Field offset: 0x44
	[SerializeField]
	private float m_VolumetricFadeDistance; //Field offset: 0x48
	[FormerlySerializedAs("affectDiffuse")]
	[SerializeField]
	private bool m_AffectDiffuse; //Field offset: 0x4C
	[FormerlySerializedAs("affectSpecular")]
	[SerializeField]
	private bool m_AffectSpecular; //Field offset: 0x4D
	[FormerlySerializedAs("nonLightmappedOnly")]
	[SerializeField]
	private bool m_NonLightmappedOnly; //Field offset: 0x4E
	[FormerlySerializedAs("shapeWidth")]
	[SerializeField]
	private float m_ShapeWidth; //Field offset: 0x50
	[FormerlySerializedAs("shapeHeight")]
	[SerializeField]
	private float m_ShapeHeight; //Field offset: 0x54
	[FormerlySerializedAs("aspectRatio")]
	[SerializeField]
	private float m_AspectRatio; //Field offset: 0x58
	[FormerlySerializedAs("shapeRadius")]
	[SerializeField]
	private float m_ShapeRadius; //Field offset: 0x5C
	[SerializeField]
	private float m_SoftnessScale; //Field offset: 0x60
	[FormerlySerializedAs("useCustomSpotLightShadowCone")]
	[SerializeField]
	private bool m_UseCustomSpotLightShadowCone; //Field offset: 0x64
	[FormerlySerializedAs("customSpotLightShadowCone")]
	[SerializeField]
	private float m_CustomSpotLightShadowCone; //Field offset: 0x68
	[FormerlySerializedAs("maxSmoothness")]
	[Range(0, 1)]
	[SerializeField]
	private float m_MaxSmoothness; //Field offset: 0x6C
	[FormerlySerializedAs("applyRangeAttenuation")]
	[SerializeField]
	private bool m_ApplyRangeAttenuation; //Field offset: 0x70
	[FormerlySerializedAs("displayAreaLightEmissiveMesh")]
	[SerializeField]
	private bool m_DisplayAreaLightEmissiveMesh; //Field offset: 0x71
	[FormerlySerializedAs("areaLightCookie")]
	[SerializeField]
	private Texture m_AreaLightCookie; //Field offset: 0x78
	[SerializeField]
	internal Texture m_IESPoint; //Field offset: 0x80
	[SerializeField]
	internal Texture m_IESSpot; //Field offset: 0x88
	[SerializeField]
	private bool m_IncludeForRayTracing; //Field offset: 0x90
	[FormerlySerializedAs("areaLightShadowCone")]
	[Range(10, 179)]
	[SerializeField]
	private float m_AreaLightShadowCone; //Field offset: 0x94
	[FormerlySerializedAs("useScreenSpaceShadows")]
	[SerializeField]
	private bool m_UseScreenSpaceShadows; //Field offset: 0x98
	[FormerlySerializedAs("interactsWithSky")]
	[SerializeField]
	private bool m_InteractsWithSky; //Field offset: 0x99
	[FormerlySerializedAs("angularDiameter")]
	[SerializeField]
	private float m_AngularDiameter; //Field offset: 0x9C
	[FormerlySerializedAs("flareSize")]
	[SerializeField]
	private float m_FlareSize; //Field offset: 0xA0
	[FormerlySerializedAs("flareTint")]
	[SerializeField]
	private Color m_FlareTint; //Field offset: 0xA4
	[FormerlySerializedAs("flareFalloff")]
	[SerializeField]
	private float m_FlareFalloff; //Field offset: 0xB4
	[FormerlySerializedAs("surfaceTexture")]
	[SerializeField]
	private Texture2D m_SurfaceTexture; //Field offset: 0xB8
	[FormerlySerializedAs("surfaceTint")]
	[SerializeField]
	private Color m_SurfaceTint; //Field offset: 0xC0
	[FormerlySerializedAs("distance")]
	[SerializeField]
	private float m_Distance; //Field offset: 0xD0
	[FormerlySerializedAs("useRayTracedShadows")]
	[SerializeField]
	private bool m_UseRayTracedShadows; //Field offset: 0xD4
	[FormerlySerializedAs("numRayTracingSamples")]
	[Range(1, 32)]
	[SerializeField]
	private int m_NumRayTracingSamples; //Field offset: 0xD8
	[FormerlySerializedAs("filterTracedShadow")]
	[SerializeField]
	private bool m_FilterTracedShadow; //Field offset: 0xDC
	[FormerlySerializedAs("filterSizeTraced")]
	[Range(1, 32)]
	[SerializeField]
	private int m_FilterSizeTraced; //Field offset: 0xE0
	[FormerlySerializedAs("sunLightConeAngle")]
	[Range(0, 2)]
	[SerializeField]
	private float m_SunLightConeAngle; //Field offset: 0xE4
	[FormerlySerializedAs("lightShadowRadius")]
	[SerializeField]
	private float m_LightShadowRadius; //Field offset: 0xE8
	[SerializeField]
	private bool m_SemiTransparentShadow; //Field offset: 0xEC
	[SerializeField]
	private bool m_ColorShadow; //Field offset: 0xED
	[SerializeField]
	private bool m_DistanceBasedFiltering; //Field offset: 0xEE
	[FormerlySerializedAs("evsmExponent")]
	[Range(5, 42)]
	[SerializeField]
	private float m_EvsmExponent; //Field offset: 0xF0
	[FormerlySerializedAs("evsmLightLeakBias")]
	[Range(0, 1)]
	[SerializeField]
	private float m_EvsmLightLeakBias; //Field offset: 0xF4
	[FormerlySerializedAs("evsmVarianceBias")]
	[Range(0, 0.001)]
	[SerializeField]
	private float m_EvsmVarianceBias; //Field offset: 0xF8
	[FormerlySerializedAs("evsmBlurPasses")]
	[Range(0, 8)]
	[SerializeField]
	private int m_EvsmBlurPasses; //Field offset: 0xFC
	[FormerlySerializedAs("lightlayersMask")]
	[SerializeField]
	private LightLayerEnum m_LightlayersMask; //Field offset: 0x100
	[FormerlySerializedAs("linkShadowLayers")]
	[SerializeField]
	private bool m_LinkShadowLayers; //Field offset: 0x104
	[FormerlySerializedAs("shadowNearPlane")]
	[SerializeField]
	private float m_ShadowNearPlane; //Field offset: 0x108
	[FormerlySerializedAs("blockerSampleCount")]
	[Range(1, 64)]
	[SerializeField]
	private int m_BlockerSampleCount; //Field offset: 0x10C
	[FormerlySerializedAs("filterSampleCount")]
	[Range(1, 64)]
	[SerializeField]
	private int m_FilterSampleCount; //Field offset: 0x110
	[FormerlySerializedAs("minFilterSize")]
	[Range(0, 1)]
	[SerializeField]
	private float m_MinFilterSize; //Field offset: 0x114
	[FormerlySerializedAs("kernelSize")]
	[Range(1, 32)]
	[SerializeField]
	private int m_KernelSize; //Field offset: 0x118
	[FormerlySerializedAs("lightAngle")]
	[Range(0, 9)]
	[SerializeField]
	private float m_LightAngle; //Field offset: 0x11C
	[FormerlySerializedAs("maxDepthBias")]
	[Range(0.0001, 0.01)]
	[SerializeField]
	private float m_MaxDepthBias; //Field offset: 0x120
	[SerializeField]
	[ValueCopy]
	private IntScalableSettingValue m_ShadowResolution; //Field offset: 0x128
	[Range(0, 1)]
	[SerializeField]
	private float m_ShadowDimmer; //Field offset: 0x130
	[Range(0, 1)]
	[SerializeField]
	private float m_VolumetricShadowDimmer; //Field offset: 0x134
	[SerializeField]
	private float m_ShadowFadeDistance; //Field offset: 0x138
	[SerializeField]
	[ValueCopy]
	private BoolScalableSettingValue m_UseContactShadow; //Field offset: 0x140
	[SerializeField]
	private bool m_RayTracedContactShadow; //Field offset: 0x148
	[SerializeField]
	private Color m_ShadowTint; //Field offset: 0x14C
	[SerializeField]
	private bool m_PenumbraTint; //Field offset: 0x15C
	[SerializeField]
	private float m_NormalBias; //Field offset: 0x160
	[SerializeField]
	private float m_SlopeBias; //Field offset: 0x164
	[SerializeField]
	private ShadowUpdateMode m_ShadowUpdateMode; //Field offset: 0x168
	[SerializeField]
	private bool m_AlwaysDrawDynamicShadows; //Field offset: 0x16C
	[SerializeField]
	private bool m_UpdateShadowOnLightMovement; //Field offset: 0x16D
	[SerializeField]
	private float m_CachedShadowTranslationThreshold; //Field offset: 0x170
	[SerializeField]
	private float m_CachedShadowAngularThreshold; //Field offset: 0x174
	[Range(0, 90)]
	[SerializeField]
	private float m_BarnDoorAngle; //Field offset: 0x178
	[SerializeField]
	private float m_BarnDoorLength; //Field offset: 0x17C
	[SerializeField]
	private bool m_preserveCachedShadow; //Field offset: 0x180
	[SerializeField]
	private bool m_OnDemandShadowRenderOnPlacement; //Field offset: 0x181
	internal bool forceRenderOnPlacement; //Field offset: 0x182
	[SerializeField]
	[ValueCopy]
	private Single[] m_ShadowCascadeRatios; //Field offset: 0x188
	[SerializeField]
	[ValueCopy]
	private Single[] m_ShadowCascadeBorders; //Field offset: 0x190
	[SerializeField]
	private int m_ShadowAlgorithm; //Field offset: 0x198
	[SerializeField]
	private int m_ShadowVariant; //Field offset: 0x19C
	[SerializeField]
	private int m_ShadowPrecision; //Field offset: 0x1A0
	[FormerlySerializedAs("useOldInspector")]
	[SerializeField]
	private bool useOldInspector; //Field offset: 0x1A4
	[FormerlySerializedAs("useVolumetric")]
	[SerializeField]
	private bool useVolumetric; //Field offset: 0x1A5
	[FormerlySerializedAs("featuresFoldout")]
	[SerializeField]
	private bool featuresFoldout; //Field offset: 0x1A6
	[ExcludeCopy]
	private HDShadowRequest[] shadowRequests; //Field offset: 0x1A8
	[ExcludeCopy]
	private Int32[] m_ShadowRequestIndices; //Field offset: 0x1B0
	[ExcludeCopy]
	internal int lightIdxForCachedShadows; //Field offset: 0x1B8
	[ExcludeCopy]
	private Vector3[] m_CachedViewPositions; //Field offset: 0x1C0
	[ExcludeCopy]
	private Plane[] m_ShadowFrustumPlanes; //Field offset: 0x1C8
	[ExcludeCopy]
	internal Matrix4x4 previousTransform; //Field offset: 0x1D0
	[ExcludeCopy]
	internal int shadowIndex; //Field offset: 0x210
	[ExcludeCopy]
	private Light m_Light; //Field offset: 0x218
	[ExcludeCopy]
	private GameObject m_ChildEmissiveMeshViewer; //Field offset: 0x220
	[ExcludeCopy]
	private MeshFilter m_EmissiveMeshFilter; //Field offset: 0x228
	[CompilerGenerated]
	[ExcludeCopy]
	private MeshRenderer <emissiveMeshRenderer>k__BackingField; //Field offset: 0x230
	[ExcludeCopy]
	private bool needRefreshEmissiveMeshesFromTimeLineUpdate; //Field offset: 0x238
	[SerializeField]
	private ShadowCastingMode m_AreaLightEmissiveMeshShadowCastingMode; //Field offset: 0x23C
	[SerializeField]
	private MotionVectorGenerationMode m_AreaLightEmissiveMeshMotionVectorGenerationMode; //Field offset: 0x240
	[SerializeField]
	private int m_AreaLightEmissiveMeshLayer; //Field offset: 0x244
	public CustomViewCallback CustomViewCallbackEvent; //Field offset: 0x248
	private TimelineWorkaround timelineWorkaround; //Field offset: 0x250
	[ExcludeCopy]
	private bool m_Animated; //Field offset: 0x280
	[ExcludeCopy]
	[SerializeField]
	private Version m_Version; //Field offset: 0x284
	[ExcludeCopy]
	[FormerlySerializedAs("lightLayers")]
	[Obsolete("Use Light.renderingLayerMask instead")]
	private LightLayerEnum m_LightLayers; //Field offset: 0x288
	[ExcludeCopy]
	[FormerlySerializedAs("m_ShadowResolutionTier")]
	[Obsolete]
	[SerializeField]
	private ShadowResolutionTier m_ObsoleteShadowResolutionTier; //Field offset: 0x28C
	[ExcludeCopy]
	[FormerlySerializedAs("m_UseShadowQualitySettings")]
	[Obsolete]
	[SerializeField]
	private bool m_ObsoleteUseShadowQualitySettings; //Field offset: 0x290
	[ExcludeCopy]
	[FormerlySerializedAs("m_CustomShadowResolution")]
	[Obsolete]
	[SerializeField]
	private int m_ObsoleteCustomShadowResolution; //Field offset: 0x294
	[ExcludeCopy]
	[FormerlySerializedAs("m_ContactShadows")]
	[Obsolete]
	[SerializeField]
	private bool m_ObsoleteContactShadows; //Field offset: 0x298
	[FormerlySerializedAs("lightTypeExtent")]
	[FormerlySerializedAs("m_LightTypeExtent")]
	[SerializeField]
	private PointLightHDType m_PointlightHDType; //Field offset: 0x29C
	[FormerlySerializedAs("spotLightShape")]
	[SerializeField]
	private SpotLightShape m_SpotLightShape; //Field offset: 0x2A0
	[SerializeField]
	private AreaLightShape m_AreaLightShape; //Field offset: 0x2A4

	public bool affectDiffuse
	{
		 get { } //Length: 5
		 set { } //Length: 250
	}

	public bool affectSpecular
	{
		 get { } //Length: 5
		 set { } //Length: 250
	}

	public bool affectsVolumetric
	{
		 get { } //Length: 8
		 set { } //Length: 246
	}

	public bool alwaysDrawDynamicShadows
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public float angularDiameter
	{
		 get { } //Length: 9
		 set { } //Length: 276
	}

	public bool applyRangeAttenuation
	{
		 get { } //Length: 5
		 set { } //Length: 315
	}

	public Texture areaLightCookie
	{
		 get { } //Length: 5
		 set { } //Length: 446
	}

	public int areaLightEmissiveMeshLayer
	{
		 get { } //Length: 7
		 set { } //Length: 317
	}

	public MotionVectorGenerationMode areaLightEmissiveMeshMotionVectorGenerationMode
	{
		 get { } //Length: 7
		 set { } //Length: 293
	}

	public ShadowCastingMode areaLightEmissiveMeshShadowCastingMode
	{
		 get { } //Length: 7
		 set { } //Length: 293
	}

	public float areaLightShadowCone
	{
		 get { } //Length: 9
		 set { } //Length: 134
	}

	public AreaLightShape areaLightShape
	{
		 get { } //Length: 7
		 set { } //Length: 363
	}

	public float aspectRatio
	{
		 get { } //Length: 6
		 set { } //Length: 361
	}

	public float barnDoorAngle
	{
		 get { } //Length: 9
		 set { } //Length: 370
	}

	public float barnDoorLength
	{
		 get { } //Length: 9
		 set { } //Length: 370
	}

	public int blockerSampleCount
	{
		 get { } //Length: 7
		 set { } //Length: 42
	}

	public float cachedShadowAngleUpdateThreshold
	{
		 get { } //Length: 9
		 set { } //Length: 24
	}

	public float cachedShadowTranslationUpdateThreshold
	{
		 get { } //Length: 9
		 set { } //Length: 24
	}

	public Color color
	{
		 get { } //Length: 138
		 set { } //Length: 146
	}

	public bool colorShadow
	{
		 get { } //Length: 8
		 set { } //Length: 259
	}

	public float customSpotLightShadowCone
	{
		 get { } //Length: 6
		 set { } //Length: 18
	}

	public bool displayAreaLightEmissiveMesh
	{
		 get { } //Length: 5
		 set { } //Length: 90
	}

	public float distance
	{
		 get { } //Length: 9
		 set { } //Length: 276
	}

	internal bool distanceBasedFiltering
	{
		internal get { } //Length: 8
		internal set { } //Length: 15
	}

	internal MeshRenderer emissiveMeshRenderer
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool enableSpotReflector
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public int evsmBlurPasses
	{
		 get { } //Length: 7
		 set { } //Length: 38
	}

	public float evsmExponent
	{
		 get { } //Length: 9
		 set { } //Length: 53
	}

	public float evsmLightLeakBias
	{
		 get { } //Length: 9
		 set { } //Length: 60
	}

	public float evsmVarianceBias
	{
		 get { } //Length: 9
		 set { } //Length: 60
	}

	public float fadeDistance
	{
		 get { } //Length: 6
		 set { } //Length: 296
	}

	public int filterSampleCount
	{
		 get { } //Length: 7
		 set { } //Length: 42
	}

	public int filterSizeTraced
	{
		 get { } //Length: 7
		 set { } //Length: 42
	}

	public bool filterTracedShadow
	{
		 get { } //Length: 8
		 set { } //Length: 15
	}

	public float flareFalloff
	{
		 get { } //Length: 9
		 set { } //Length: 276
	}

	public float flareSize
	{
		 get { } //Length: 9
		 set { } //Length: 276
	}

	public Color flareTint
	{
		 get { } //Length: 14
		 set { } //Length: 363
	}

	internal Texture IESPoint
	{
		internal get { } //Length: 8
		internal set { } //Length: 523
	}

	internal Texture IESSpot
	{
		internal get { } //Length: 8
		internal set { } //Length: 608
	}

	public Texture IESTexture
	{
		 get { } //Length: 135
		 set { } //Length: 154
	}

	public bool includeForRayTracing
	{
		 get { } //Length: 8
		 set { } //Length: 324
	}

	public float innerSpotPercent
	{
		 get { } //Length: 6
		 set { } //Length: 306
	}

	public float innerSpotPercent01
	{
		 get { } //Length: 14
	}

	public float intensity
	{
		 get { } //Length: 6
		 set { } //Length: 64
	}

	public bool interactsWithSky
	{
		 get { } //Length: 125
		 set { } //Length: 259
	}

	public int kernelSize
	{
		 get { } //Length: 7
		 set { } //Length: 42
	}

	internal Light legacyLight
	{
		internal get { } //Length: 261
	}

	public float lightAngle
	{
		 get { } //Length: 9
		 set { } //Length: 60
	}

	public float lightDimmer
	{
		 get { } //Length: 6
		 set { } //Length: 296
	}

	public LightLayerEnum lightlayersMask
	{
		 get { } //Length: 182
		 set { } //Length: 488
	}

	public float lightShadowRadius
	{
		 get { } //Length: 9
		 set { } //Length: 32
	}

	public LightUnit lightUnit
	{
		 get { } //Length: 4
		 set { } //Length: 856
	}

	public bool linkShadowLayers
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public float luxAtDistance
	{
		 get { } //Length: 6
		 set { } //Length: 64
	}

	public float maxDepthBias
	{
		 get { } //Length: 9
		 set { } //Length: 53
	}

	public float maxSmoothness
	{
		 get { } //Length: 6
		 set { } //Length: 51
	}

	public float minFilterSize
	{
		 get { } //Length: 9
		 set { } //Length: 60
	}

	public bool nonLightmappedOnly
	{
		 get { } //Length: 5
		 set { } //Length: 358
	}

	public float normalBias
	{
		 get { } //Length: 9
		 set { } //Length: 24
	}

	public int numRayTracingSamples
	{
		 get { } //Length: 7
		 set { } //Length: 42
	}

	public bool onDemandShadowRenderOnPlacement
	{
		 get { } //Length: 8
		 set { } //Length: 15
	}

	public bool penumbraTint
	{
		 get { } //Length: 8
		 set { } //Length: 259
	}

	public bool preserveCachedShadow
	{
		 get { } //Length: 8
		 set { } //Length: 15
	}

	public float range
	{
		 get { } //Length: 96
		 set { } //Length: 112
	}

	public bool rayTraceContactShadow
	{
		 get { } //Length: 8
		 set { } //Length: 15
	}

	public bool semiTransparentShadow
	{
		 get { } //Length: 8
		 set { } //Length: 15
	}

	internal int shadowAlgorithm
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	internal Single[] shadowCascadeBorders
	{
		internal get { } //Length: 8
		internal set { } //Length: 82
	}

	internal Single[] shadowCascadeRatios
	{
		internal get { } //Length: 8
		internal set { } //Length: 82
	}

	public float shadowDimmer
	{
		 get { } //Length: 9
		 set { } //Length: 305
	}

	public float shadowFadeDistance
	{
		 get { } //Length: 9
		 set { } //Length: 305
	}

	private ShadowMapType shadowMapType
	{
		private get { } //Length: 95
	}

	public float shadowNearPlane
	{
		 get { } //Length: 9
		 set { } //Length: 165
	}

	internal int shadowPrecision
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	public IntScalableSettingValue shadowResolution
	{
		 get { } //Length: 8
	}

	public Color shadowTint
	{
		 get { } //Length: 14
		 set { } //Length: 360
	}

	public ShadowUpdateMode shadowUpdateMode
	{
		 get { } //Length: 7
		 set { } //Length: 235
	}

	internal int shadowVariant
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	public float shapeHeight
	{
		 get { } //Length: 6
		 set { } //Length: 351
	}

	public float shapeRadius
	{
		 get { } //Length: 6
		 set { } //Length: 361
	}

	public float shapeWidth
	{
		 get { } //Length: 6
		 set { } //Length: 351
	}

	public float slopeBias
	{
		 get { } //Length: 9
		 set { } //Length: 24
	}

	public float softnessScale
	{
		 get { } //Length: 6
		 set { } //Length: 128
	}

	public float spotIESCutoffPercent
	{
		 get { } //Length: 6
		 set { } //Length: 296
	}

	public float spotIESCutoffPercent01
	{
		 get { } //Length: 14
	}

	public SpotLightShape spotLightShape
	{
		 get { } //Length: 7
		 set { } //Length: 567
	}

	public float sunLightConeAngle
	{
		 get { } //Length: 9
		 set { } //Length: 60
	}

	public Texture2D surfaceTexture
	{
		 get { } //Length: 8
		 set { } //Length: 358
	}

	public Color surfaceTint
	{
		 get { } //Length: 14
		 set { } //Length: 360
	}

	public HDLightType type
	{
		 get { } //Length: 35
		 set { } //Length: 803
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDAdditionalLightData.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	public bool updateUponLightMovement
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	internal bool useColorTemperature
	{
		internal get { } //Length: 96
		internal set { } //Length: 212
	}

	public BoolScalableSettingValue useContactShadow
	{
		 get { } //Length: 8
	}

	public bool useCustomSpotLightShadowCone
	{
		 get { } //Length: 5
		 set { } //Length: 9
	}

	public bool useRayTracedShadows
	{
		 get { } //Length: 8
		 set { } //Length: 259
	}

	public bool useScreenSpaceShadows
	{
		 get { } //Length: 8
		 set { } //Length: 259
	}

	public float volumetricDimmer
	{
		 get { } //Length: 19
		 set { } //Length: 296
	}

	public float volumetricFadeDistance
	{
		 get { } //Length: 6
		 set { } //Length: 296
	}

	public float volumetricShadowDimmer
	{
		 get { } //Length: 22
		 set { } //Length: 305
	}

	private static HDAdditionalLightData() { }

	public HDAdditionalLightData() { }

	[CompilerGenerated]
	private bool <set_spotLightShape>b__519_0(LightUnit u) { }

	[CompilerGenerated]
	private bool <set_type>b__516_0(LightUnit u) { }

	private void Awake() { }

	internal HDLightType ComputeLightType(Light attachedLight) { }

	public void CopyTo(HDAdditionalLightData data) { }

	private void CreateChildEmissiveMeshViewerIfNeeded() { }

	internal void CreateHDLightRenderEntity(bool autoDestroy = false) { }

	private void DestroyChildEmissiveMeshViewer() { }

	internal void DestroyHDLightRenderEntity() { }

	public void EnableColorTemperature(bool enable) { }

	public void EnableShadows(bool enabled) { }

	public bool get_affectDiffuse() { }

	public bool get_affectSpecular() { }

	public bool get_affectsVolumetric() { }

	public bool get_alwaysDrawDynamicShadows() { }

	public float get_angularDiameter() { }

	public bool get_applyRangeAttenuation() { }

	public Texture get_areaLightCookie() { }

	public int get_areaLightEmissiveMeshLayer() { }

	public MotionVectorGenerationMode get_areaLightEmissiveMeshMotionVectorGenerationMode() { }

	public ShadowCastingMode get_areaLightEmissiveMeshShadowCastingMode() { }

	public float get_areaLightShadowCone() { }

	public AreaLightShape get_areaLightShape() { }

	public float get_aspectRatio() { }

	public float get_barnDoorAngle() { }

	public float get_barnDoorLength() { }

	public int get_blockerSampleCount() { }

	public float get_cachedShadowAngleUpdateThreshold() { }

	public float get_cachedShadowTranslationUpdateThreshold() { }

	public Color get_color() { }

	public bool get_colorShadow() { }

	public float get_customSpotLightShadowCone() { }

	public bool get_displayAreaLightEmissiveMesh() { }

	public float get_distance() { }

	internal bool get_distanceBasedFiltering() { }

	[CompilerGenerated]
	internal MeshRenderer get_emissiveMeshRenderer() { }

	public bool get_enableSpotReflector() { }

	public int get_evsmBlurPasses() { }

	public float get_evsmExponent() { }

	public float get_evsmLightLeakBias() { }

	public float get_evsmVarianceBias() { }

	public float get_fadeDistance() { }

	public int get_filterSampleCount() { }

	public int get_filterSizeTraced() { }

	public bool get_filterTracedShadow() { }

	public float get_flareFalloff() { }

	public float get_flareSize() { }

	public Color get_flareTint() { }

	internal Texture get_IESPoint() { }

	internal Texture get_IESSpot() { }

	public Texture get_IESTexture() { }

	public bool get_includeForRayTracing() { }

	public float get_innerSpotPercent() { }

	public float get_innerSpotPercent01() { }

	public float get_intensity() { }

	public bool get_interactsWithSky() { }

	public int get_kernelSize() { }

	internal Light get_legacyLight() { }

	public float get_lightAngle() { }

	public float get_lightDimmer() { }

	public LightLayerEnum get_lightlayersMask() { }

	public float get_lightShadowRadius() { }

	public LightUnit get_lightUnit() { }

	public bool get_linkShadowLayers() { }

	public float get_luxAtDistance() { }

	public float get_maxDepthBias() { }

	public float get_maxSmoothness() { }

	public float get_minFilterSize() { }

	public bool get_nonLightmappedOnly() { }

	public float get_normalBias() { }

	public int get_numRayTracingSamples() { }

	public bool get_onDemandShadowRenderOnPlacement() { }

	public bool get_penumbraTint() { }

	public bool get_preserveCachedShadow() { }

	public float get_range() { }

	public bool get_rayTraceContactShadow() { }

	public bool get_semiTransparentShadow() { }

	internal int get_shadowAlgorithm() { }

	internal Single[] get_shadowCascadeBorders() { }

	internal Single[] get_shadowCascadeRatios() { }

	public float get_shadowDimmer() { }

	public float get_shadowFadeDistance() { }

	private ShadowMapType get_shadowMapType() { }

	public float get_shadowNearPlane() { }

	internal int get_shadowPrecision() { }

	public IntScalableSettingValue get_shadowResolution() { }

	public Color get_shadowTint() { }

	public ShadowUpdateMode get_shadowUpdateMode() { }

	internal int get_shadowVariant() { }

	public float get_shapeHeight() { }

	public float get_shapeRadius() { }

	public float get_shapeWidth() { }

	public float get_slopeBias() { }

	public float get_softnessScale() { }

	public float get_spotIESCutoffPercent() { }

	public float get_spotIESCutoffPercent01() { }

	public SpotLightShape get_spotLightShape() { }

	public float get_sunLightConeAngle() { }

	public Texture2D get_surfaceTexture() { }

	public Color get_surfaceTint() { }

	public HDLightType get_type() { }

	public bool get_updateUponLightMovement() { }

	internal bool get_useColorTemperature() { }

	public BoolScalableSettingValue get_useContactShadow() { }

	public bool get_useCustomSpotLightShadowCone() { }

	public bool get_useRayTracedShadows() { }

	public bool get_useScreenSpaceShadows() { }

	public float get_volumetricDimmer() { }

	public float get_volumetricFadeDistance() { }

	public float get_volumetricShadowDimmer() { }

	internal static float GetAreaLightOffsetForShadows(Vector2 shapeSize, float coneAngle) { }

	public uint GetLightLayers() { }

	public HDLightTypeAndShape GetLightTypeAndShape() { }

	private string GetLightTypeName() { }

	internal int GetResolutionFromSettings(ShadowMapType shadowMapType, HDShadowInitParameters initParameters) { }

	internal int GetResolutionFromSettings(HDLightType lightType, HDShadowInitParameters initParameters) { }

	public uint GetShadowLayers() { }

	internal ShadowMapType GetShadowMapType(HDLightType lightType) { }

	private int GetShadowRequestCount(HDShadowSettings shadowSettings, HDLightType lightType) { }

	internal ShadowMapUpdateType GetShadowUpdateType(HDLightType lightType) { }

	public static LightUnit[] GetSupportedLightUnits(HDLightType type, SpotLightShape spotLightShape) { }

	public LightUnit[] GetSupportedLightUnits() { }

	public static void InitDefaultHDAdditionalLightData(HDAdditionalLightData lightData) { }

	internal bool IsOverlapping() { }

	public static bool IsValidLightUnitForType(HDLightType type, SpotLightShape spotLightShape, LightUnit unit) { }

	private void LateUpdate() { }

	internal static int LightLayerToRenderingLayerMask(int lightLayer, int renderingLayerMask) { }

	private void Migrate() { }

	private void OnDestroy() { }

	private void OnDidApplyAnimationProperties() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	internal void RefreshCachedShadow() { }

	internal static int RenderingLayerMaskToLightLayer(int renderingLayerMask) { }

	public void RequestShadowMapRendering() { }

	public void RequestSubShadowMapRendering(int shadowIndex) { }

	internal void ReserveShadowMap(Camera camera, HDShadowManager shadowManager, HDShadowSettings shadowSettings, in HDShadowInitParameters initParameters, in VisibleLight visibleLight, HDLightType lightType) { }

	private void Reset() { }

	private void ResolveAreaShape() { }

	public void set_affectDiffuse(bool value) { }

	public void set_affectSpecular(bool value) { }

	public void set_affectsVolumetric(bool value) { }

	public void set_alwaysDrawDynamicShadows(bool value) { }

	public void set_angularDiameter(float value) { }

	public void set_applyRangeAttenuation(bool value) { }

	public void set_areaLightCookie(Texture value) { }

	public void set_areaLightEmissiveMeshLayer(int value) { }

	public void set_areaLightEmissiveMeshMotionVectorGenerationMode(MotionVectorGenerationMode value) { }

	public void set_areaLightEmissiveMeshShadowCastingMode(ShadowCastingMode value) { }

	public void set_areaLightShadowCone(float value) { }

	public void set_areaLightShape(AreaLightShape value) { }

	public void set_aspectRatio(float value) { }

	public void set_barnDoorAngle(float value) { }

	public void set_barnDoorLength(float value) { }

	public void set_blockerSampleCount(int value) { }

	public void set_cachedShadowAngleUpdateThreshold(float value) { }

	public void set_cachedShadowTranslationUpdateThreshold(float value) { }

	public void set_color(Color value) { }

	public void set_colorShadow(bool value) { }

	public void set_customSpotLightShadowCone(float value) { }

	public void set_displayAreaLightEmissiveMesh(bool value) { }

	public void set_distance(float value) { }

	internal void set_distanceBasedFiltering(bool value) { }

	[CompilerGenerated]
	private void set_emissiveMeshRenderer(MeshRenderer value) { }

	public void set_enableSpotReflector(bool value) { }

	public void set_evsmBlurPasses(int value) { }

	public void set_evsmExponent(float value) { }

	public void set_evsmLightLeakBias(float value) { }

	public void set_evsmVarianceBias(float value) { }

	public void set_fadeDistance(float value) { }

	public void set_filterSampleCount(int value) { }

	public void set_filterSizeTraced(int value) { }

	public void set_filterTracedShadow(bool value) { }

	public void set_flareFalloff(float value) { }

	public void set_flareSize(float value) { }

	public void set_flareTint(Color value) { }

	internal void set_IESPoint(Texture value) { }

	internal void set_IESSpot(Texture value) { }

	public void set_IESTexture(Texture value) { }

	public void set_includeForRayTracing(bool value) { }

	public void set_innerSpotPercent(float value) { }

	public void set_intensity(float value) { }

	public void set_interactsWithSky(bool value) { }

	public void set_kernelSize(int value) { }

	public void set_lightAngle(float value) { }

	public void set_lightDimmer(float value) { }

	public void set_lightlayersMask(LightLayerEnum value) { }

	public void set_lightShadowRadius(float value) { }

	public void set_lightUnit(LightUnit value) { }

	public void set_linkShadowLayers(bool value) { }

	public void set_luxAtDistance(float value) { }

	public void set_maxDepthBias(float value) { }

	public void set_maxSmoothness(float value) { }

	public void set_minFilterSize(float value) { }

	public void set_nonLightmappedOnly(bool value) { }

	public void set_normalBias(float value) { }

	public void set_numRayTracingSamples(int value) { }

	public void set_onDemandShadowRenderOnPlacement(bool value) { }

	public void set_penumbraTint(bool value) { }

	public void set_preserveCachedShadow(bool value) { }

	public void set_range(float value) { }

	public void set_rayTraceContactShadow(bool value) { }

	public void set_semiTransparentShadow(bool value) { }

	internal void set_shadowAlgorithm(int value) { }

	internal void set_shadowCascadeBorders(Single[] value) { }

	internal void set_shadowCascadeRatios(Single[] value) { }

	public void set_shadowDimmer(float value) { }

	public void set_shadowFadeDistance(float value) { }

	public void set_shadowNearPlane(float value) { }

	internal void set_shadowPrecision(int value) { }

	public void set_shadowTint(Color value) { }

	public void set_shadowUpdateMode(ShadowUpdateMode value) { }

	internal void set_shadowVariant(int value) { }

	public void set_shapeHeight(float value) { }

	public void set_shapeRadius(float value) { }

	public void set_shapeWidth(float value) { }

	public void set_slopeBias(float value) { }

	public void set_softnessScale(float value) { }

	public void set_spotIESCutoffPercent(float value) { }

	public void set_spotLightShape(SpotLightShape value) { }

	public void set_sunLightConeAngle(float value) { }

	public void set_surfaceTexture(Texture2D value) { }

	public void set_surfaceTint(Color value) { }

	public void set_type(HDLightType value) { }

	public void set_updateUponLightMovement(bool value) { }

	internal void set_useColorTemperature(bool value) { }

	public void set_useCustomSpotLightShadowCone(bool value) { }

	public void set_useRayTracedShadows(bool value) { }

	public void set_useScreenSpaceShadows(bool value) { }

	public void set_volumetricDimmer(float value) { }

	public void set_volumetricFadeDistance(float value) { }

	public void set_volumetricShadowDimmer(float value) { }

	public void SetAreaLightSize(Vector2 size) { }

	public void SetBoxSpotSize(Vector2 size) { }

	public void SetColor(Color color, float colorTemperature = -1) { }

	private void SetCommonShadowRequestSettings(HDShadowRequest shadowRequest, VisibleLight visibleLight, float forwardOffset, Vector3 cameraPos, Matrix4x4 invViewProjection, Vector2 viewportSize, int lightIndex, HDLightType lightType, HDShadowFilteringQuality filteringQuality, HDAreaShadowFilteringQuality areaFilteringQuality) { }

	public void SetCookie(Texture cookie) { }

	public void SetCookie(Texture cookie, Vector2 directionalLightCookieSize) { }

	public void SetCullingMask(int cullingMask) { }

	public void SetDirectionalShadowTint(Color tint) { }

	private void SetEmissiveMeshRendererEnabled(bool enabled) { }

	public void SetIntensity(float intensity) { }

	public void SetIntensity(float intensity, LightUnit unit) { }

	public Single[] SetLayerShadowCullDistances(Single[] layerShadowCullDistances) { }

	public void SetLightDimmer(float dimmer = 1, float volumetricDimmer = 1) { }

	private void SetLightIntensityPunctual(float intensity) { }

	public void SetLightLayer(LightLayerEnum lightLayerMask, LightLayerEnum shadowLayerMask) { }

	public void SetLightTypeAndShape(HDLightTypeAndShape typeAndShape) { }

	public void SetLightUnit(LightUnit unit) { }

	public void SetPCSSParams(int blockerSampleCount = 16, int filterSampleCount = 24, float minFilterSize = 0,01, float radiusScaleForSoftness = 1) { }

	public void SetRange(float range) { }

	public void SetShadowDimmer(float shadowDimmer = 1, float volumetricShadowDimmer = 1) { }

	public void SetShadowFadeDistance(float distance) { }

	public void SetShadowLightLayer(LightLayerEnum shadowLayerMask) { }

	public void SetShadowNearPlane(float nearPlaneDistance) { }

	public void SetShadowResolution(int resolution) { }

	public void SetShadowResolutionLevel(int level) { }

	public void SetShadowResolutionOverride(bool useOverride) { }

	public void SetShadowUpdateMode(ShadowUpdateMode updateMode) { }

	public void SetSpotAngle(float angle, float innerSpotPercent = 0) { }

	public void SetSpotLightLuxAt(float luxIntensity, float distance) { }

	internal bool ShadowIsUpdatedEveryFrame() { }

	internal bool ShadowsEnabled() { }

	private void Start() { }

	internal static HDLightType TranslateLightType(LightType lightType, PointLightHDType pointLightType) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDAdditionalLightData.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDAdditionalLightData.Version>.set_version(Version value) { }

	public void UpdateAllLightValues() { }

	internal void UpdateAllLightValues(bool fromTimeLine) { }

	internal void UpdateAreaLightEmissiveMesh(bool fromTimeLine = false) { }

	private void UpdateBounds() { }

	private void UpdateBoxLightBounds() { }

	private void UpdateDirectionalShadowRequest(HDShadowManager manager, HDShadowSettings shadowSettings, VisibleLight visibleLight, CullingResults cullResults, Vector2 viewportSize, int requestIndex, int lightIndex, Vector3 cameraPos, HDShadowRequest shadowRequest, out Matrix4x4 invViewProjection) { }

	private void UpdateLightIntensity() { }

	private void UpdatePyramidLightBounds() { }

	private void UpdateRectangleLightBounds() { }

	internal void UpdateRenderEntity() { }

	internal int UpdateShadowRequest(HDCamera hdCamera, HDShadowManager manager, HDShadowSettings shadowSettings, VisibleLight visibleLight, CullingResults cullResults, int lightIndex, LightingDebugSettings lightingDebugSettings, HDShadowFilteringQuality filteringQuality, HDAreaShadowFilteringQuality areaFilteringQuality, out int shadowRequestCount) { }

	internal void UpdateShadowRequestData(HDCamera hdCamera, HDShadowManager manager, HDShadowSettings shadowSettings, VisibleLight visibleLight, CullingResults cullResults, int lightIndex, LightingDebugSettings lightingDebugSettings, HDShadowFilteringQuality filteringQuality, HDAreaShadowFilteringQuality areaFilteringQuality, Vector2 viewportSize, HDLightType lightType, int shadowIndex, ref HDShadowRequest shadowRequest) { }

	private void UpdateShapeSize() { }

	private void UpdateTubeLightBounds() { }

}

