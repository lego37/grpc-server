namespace UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public abstract class HDProbe : MonoBehaviour, IVersionable<Version>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__166_0(HDProbe p) { }

		internal void <.cctor>b__166_1(HDProbe p) { }

		internal void <.cctor>b__166_2(HDProbe data) { }

		internal void <.cctor>b__166_3(HDProbe data) { }

		internal void <.cctor>b__166_4(HDProbe data) { }

		internal void <.cctor>b__166_5(HDProbe data) { }

	}

	internal struct RenderData
	{
		[FormerlySerializedAs("worldToCameraRHS")]
		[SerializeField]
		private Matrix4x4 m_WorldToCameraRHS; //Field offset: 0x0
		[FormerlySerializedAs("projectionMatrix")]
		[SerializeField]
		private Matrix4x4 m_ProjectionMatrix; //Field offset: 0x40
		[FormerlySerializedAs("capturePosition")]
		[SerializeField]
		private Vector3 m_CapturePosition; //Field offset: 0x80
		[SerializeField]
		private Quaternion m_CaptureRotation; //Field offset: 0x8C
		[SerializeField]
		private float m_FieldOfView; //Field offset: 0x9C
		[SerializeField]
		private float m_Aspect; //Field offset: 0xA0

		public float aspect
		{
			 get { } //Length: 9
		}

		public Vector3 capturePosition
		{
			 get { } //Length: 25
		}

		public Quaternion captureRotation
		{
			 get { } //Length: 14
		}

		public float fieldOfView
		{
			 get { } //Length: 9
		}

		public Matrix4x4 projectionMatrix
		{
			 get { } //Length: 35
		}

		public Matrix4x4 worldToCameraRHS
		{
			 get { } //Length: 34
		}

		public RenderData(CameraSettings camera, CameraPositionSettings position) { }

		public RenderData(Matrix4x4 worldToCameraRHS, Matrix4x4 projectionMatrix, Vector3 capturePosition, Quaternion captureRotation, float fov, float aspect) { }

		public float get_aspect() { }

		public Vector3 get_capturePosition() { }

		public Quaternion get_captureRotation() { }

		public float get_fieldOfView() { }

		public Matrix4x4 get_projectionMatrix() { }

		public Matrix4x4 get_worldToCameraRHS() { }

	}

	internal enum Version
	{
		Initial = 0,
		ProbeSettings = 1,
		SeparatePassThrough = 2,
		UpgradeFrameSettingsToStruct = 3,
		AddFrameSettingSpecularLighting = 4,
		AddReflectionFrameSetting = 5,
		AddFrameSettingDirectSpecularLighting = 6,
		PlanarResolutionScalability = 7,
		UpdateMSAA = 8,
	}

	protected static readonly MigrationDescription<Version, HDProbe> k_Migration; //Field offset: 0x0
	[SerializeField]
	protected ProbeSettings m_ProbeSettings; //Field offset: 0x20
	[SerializeField]
	private ProbeSettingsOverride m_ProbeSettingsOverride; //Field offset: 0x1D0
	[SerializeField]
	private ReflectionProxyVolumeComponent m_ProxyVolume; //Field offset: 0x1D8
	[SerializeField]
	private Texture m_BakedTexture; //Field offset: 0x1E0
	[SerializeField]
	private Texture m_CustomTexture; //Field offset: 0x1E8
	[SerializeField]
	private RenderData m_BakedRenderData; //Field offset: 0x1F0
	[SerializeField]
	private RenderData m_CustomRenderData; //Field offset: 0x294
	private RTHandle m_RealtimeTexture; //Field offset: 0x338
	private RTHandle m_RealtimeDepthBuffer; //Field offset: 0x340
	private RenderData m_RealtimeRenderData; //Field offset: 0x348
	private bool m_WasRenderedSinceLastOnDemandRequest; //Field offset: 0x3EC
	private ProbeRenderSteps m_RemainingRenderSteps; //Field offset: 0x3F0
	private bool m_HasPendingRenderRequest; //Field offset: 0x3F4
	private uint m_RealtimeRenderCount; //Field offset: 0x3F8
	private int m_LastStepFrameCount; //Field offset: 0x3FC
	[SerializeField]
	private bool m_HasValidSHForNormalization; //Field offset: 0x400
	[SerializeField]
	private SphericalHarmonicsL2 m_SHForNormalization; //Field offset: 0x404
	[SerializeField]
	private Vector3 m_SHValidForCapturePosition; //Field offset: 0x470
	[SerializeField]
	private Vector3 m_SHValidForSourcePosition; //Field offset: 0x47C
	internal String[] probeName; //Field offset: 0x488
	private float m_ProbeExposureValue; //Field offset: 0x490
	[CompilerGenerated]
	private bool <ExposureControlEnabled>k__BackingField; //Field offset: 0x494
	[CompilerGenerated]
	private bool <wasRenderedAfterOnEnable>k__BackingField; //Field offset: 0x495
	[SerializeField]
	private Version m_HDProbeVersion; //Field offset: 0x498
	[FormerlySerializedAs("m_InfiniteProjection")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	protected bool m_ObsoleteInfiniteProjection; //Field offset: 0x49C
	[FormerlySerializedAs("m_InfluenceVolume")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	protected InfluenceVolume m_ObsoleteInfluenceVolume; //Field offset: 0x4A0
	[FormerlySerializedAs("m_FrameSettings")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private ObsoleteFrameSettings m_ObsoleteFrameSettings; //Field offset: 0x4A8
	[FormerlySerializedAs("multiplier")]
	[FormerlySerializedAs("m_Dimmer")]
	[FormerlySerializedAs("dimmer")]
	[FormerlySerializedAs("m_Multiplier")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	protected float m_ObsoleteMultiplier; //Field offset: 0x4B0
	[FormerlySerializedAs("weight")]
	[FormerlySerializedAs("m_Weight")]
	[Obsolete("For Data Migration")]
	[Range(0, 1)]
	[SerializeField]
	protected float m_ObsoleteWeight; //Field offset: 0x4B4
	[FormerlySerializedAs("m_Mode")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	protected Mode m_ObsoleteMode; //Field offset: 0x4B8
	[FormerlySerializedAs("lightLayers")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private LightLayerEnum m_ObsoleteLightLayers; //Field offset: 0x4BC
	[FormerlySerializedAs("m_CaptureSettings")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	internal ObsoleteCaptureSettings m_ObsoleteCaptureSettings; //Field offset: 0x4C0

	public RenderData bakedRenderData
	{
		 get { } //Length: 113
		 set { } //Length: 110
	}

	public Texture bakedTexture
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public BoundingSphere boundingSphere
	{
		 get { } //Length: 309
	}

	public Bounds bounds
	{
		 get { } //Length: 491
	}

	public CubeReflectionResolution cubeResolution
	{
		 get { } //Length: 516
	}

	public RenderData customRenderData
	{
		 get { } //Length: 113
		 set { } //Length: 110
	}

	public Texture customTexture
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public bool ExposureControlEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float fadeDistance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public FrameSettings frameSettings
	{
		 get { } //Length: 8
	}

	public FrameSettingsOverrideMask frameSettingsOverrideMask
	{
		 get { } //Length: 8
	}

	internal bool hasEverRendered
	{
		internal get { } //Length: 11
	}

	internal Vector3 influenceExtents
	{
		internal get { } //Length: 71
	}

	internal Matrix4x4 influenceToWorld
	{
		internal get { } //Length: 613
	}

	public private InfluenceVolume influenceVolume
	{
		 get { } //Length: 175
		private set { } //Length: 82
	}

	public bool isProjectionInfinite
	{
		 get { } //Length: 426
	}

	public LightLayerEnum lightLayers
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public uint lightLayersAsUInt
	{
		 get { } //Length: 14
	}

	public Mode mode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float multiplier
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public Vector3 proxyExtents
	{
		 get { } //Length: 553
	}

	internal Matrix4x4 proxyToWorld
	{
		internal get { } //Length: 866
	}

	public ReflectionProxyVolumeComponent proxyVolume
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public float rangeCompressionFactor
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public RenderTexture realtimeDepthTexture
	{
		 get { } //Length: 18
		 set { } //Length: 292
	}

	public RTHandle realtimeDepthTextureRTH
	{
		 get { } //Length: 8
	}

	public RealtimeMode realtimeMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public RenderData realtimeRenderData
	{
		 get { } //Length: 113
		 set { } //Length: 110
	}

	public RenderTexture realtimeTexture
	{
		 get { } //Length: 18
		 set { } //Length: 292
	}

	public RTHandle realtimeTextureRTH
	{
		 get { } //Length: 8
	}

	public RenderData renderData
	{
		 get { } //Length: 368
	}

	internal bool requiresRealtimeUpdate
	{
		internal get { } //Length: 164
	}

	public PlanarReflectionAtlasResolution resolution
	{
		 get { } //Length: 517
	}

	public ProbeSettings settings
	{
		 get { } //Length: 673
	}

	public ProbeSettings settingsRaw
	{
		 get { } //Length: 5
	}

	public Texture texture
	{
		 get { } //Length: 11
	}

	public bool timeSlicing
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public ProbeType type
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDProbe.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	public internal bool useInfluenceVolumeAsProxyVolume
	{
		 get { } //Length: 5
		internal set { } //Length: 4
	}

	internal bool wasRenderedAfterOnEnable
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public float weight
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private static HDProbe() { }

	protected HDProbe() { }

	private void DequeueSHRequest() { }

	private void EnqueueAllRenderSteps() { }

	public RenderData get_bakedRenderData() { }

	public Texture get_bakedTexture() { }

	public BoundingSphere get_boundingSphere() { }

	public Bounds get_bounds() { }

	public CubeReflectionResolution get_cubeResolution() { }

	public RenderData get_customRenderData() { }

	public Texture get_customTexture() { }

	[CompilerGenerated]
	public bool get_ExposureControlEnabled() { }

	public float get_fadeDistance() { }

	public FrameSettings get_frameSettings() { }

	public FrameSettingsOverrideMask get_frameSettingsOverrideMask() { }

	internal bool get_hasEverRendered() { }

	internal Vector3 get_influenceExtents() { }

	internal Matrix4x4 get_influenceToWorld() { }

	public InfluenceVolume get_influenceVolume() { }

	public bool get_isProjectionInfinite() { }

	public LightLayerEnum get_lightLayers() { }

	public uint get_lightLayersAsUInt() { }

	public Mode get_mode() { }

	public float get_multiplier() { }

	public Vector3 get_proxyExtents() { }

	internal Matrix4x4 get_proxyToWorld() { }

	public ReflectionProxyVolumeComponent get_proxyVolume() { }

	public float get_rangeCompressionFactor() { }

	public RenderTexture get_realtimeDepthTexture() { }

	public RTHandle get_realtimeDepthTextureRTH() { }

	public RealtimeMode get_realtimeMode() { }

	public RenderData get_realtimeRenderData() { }

	public RenderTexture get_realtimeTexture() { }

	public RTHandle get_realtimeTextureRTH() { }

	public RenderData get_renderData() { }

	internal bool get_requiresRealtimeUpdate() { }

	public PlanarReflectionAtlasResolution get_resolution() { }

	public ProbeSettings get_settings() { }

	public ProbeSettings get_settingsRaw() { }

	public Texture get_texture() { }

	public bool get_timeSlicing() { }

	public ProbeType get_type() { }

	public bool get_useInfluenceVolumeAsProxyVolume() { }

	[CompilerGenerated]
	internal bool get_wasRenderedAfterOnEnable() { }

	public float get_weight() { }

	public RenderData GetRenderData(Mode targetMode) { }

	internal bool GetSHForNormalization(out Vector4 outL0L1, out Vector4 outL2_1, out float outL2_2) { }

	public Texture GetTexture(Mode targetMode) { }

	internal uint GetTextureHash() { }

	private bool HasRemainingRenderSteps() { }

	internal bool HasValidRenderedData() { }

	internal void IncrementRealtimeRenderCount() { }

	internal ProbeRenderSteps NextRenderSteps() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override void PrepareCulling() { }

	internal float ProbeExposureValue() { }

	internal void RepeatRenderSteps(ProbeRenderSteps renderSteps) { }

	public void RequestRenderNextUpdate() { }

	public void set_bakedRenderData(RenderData value) { }

	public void set_bakedTexture(Texture value) { }

	public void set_customRenderData(RenderData value) { }

	public void set_customTexture(Texture value) { }

	[CompilerGenerated]
	public void set_ExposureControlEnabled(bool value) { }

	public void set_fadeDistance(float value) { }

	private void set_influenceVolume(InfluenceVolume value) { }

	public void set_lightLayers(LightLayerEnum value) { }

	public void set_mode(Mode value) { }

	public void set_multiplier(float value) { }

	public void set_proxyVolume(ReflectionProxyVolumeComponent value) { }

	public void set_rangeCompressionFactor(float value) { }

	public void set_realtimeDepthTexture(RenderTexture value) { }

	public void set_realtimeMode(RealtimeMode value) { }

	public void set_realtimeRenderData(RenderData value) { }

	public void set_realtimeTexture(RenderTexture value) { }

	public void set_timeSlicing(bool value) { }

	protected void set_type(ProbeType value) { }

	internal void set_useInfluenceVolumeAsProxyVolume(bool value) { }

	[CompilerGenerated]
	private void set_wasRenderedAfterOnEnable(bool value) { }

	public void set_weight(float value) { }

	public Texture SetDepthTexture(Mode targetMode, Texture texture) { }

	internal void SetIsRendered() { }

	private void SetOrReleaseCustomTextureReference() { }

	internal void SetProbeExposureValue(float exposure) { }

	public void SetRenderData(Mode targetMode, RenderData renderData) { }

	public Texture SetTexture(Mode targetMode, Texture texture) { }

	internal void TryUpdateLuminanceSHL2ForNormalization() { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDProbe.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDProbe.Version>.set_version(Version value) { }

	private void UpdateProbeName() { }

}

