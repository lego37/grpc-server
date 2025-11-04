namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Sky/Volumetric Clouds", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class VolumetricClouds : VolumeComponent, IVersionable<Version>, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__89_0(VolumetricClouds c) { }

		internal void <.cctor>b__89_1(VolumetricClouds c) { }

	}

	internal enum CloudControl
	{
		Simple = 0,
		Advanced = 1,
		Manual = 2,
	}

	internal sealed class CloudControlParameter : VolumeParameter<CloudControl>
	{

		public CloudControlParameter(CloudControl value, bool overrideState = false) { }

	}

	internal enum CloudErosionNoise
	{
		Worley32 = 0,
		Perlin32 = 1,
	}

	internal sealed class CloudErosionNoiseParameter : VolumeParameter<CloudErosionNoise>
	{

		public CloudErosionNoiseParameter(CloudErosionNoise value, bool overrideState = false) { }

	}

	internal enum CloudFadeInMode
	{
		Automatic = 0,
		Manual = 1,
	}

	internal sealed class CloudFadeInModeParameter : VolumeParameter<CloudFadeInMode>
	{

		public CloudFadeInModeParameter(CloudFadeInMode value, bool overrideState = false) { }

	}

	internal enum CloudMapResolution
	{
		Low32x32 = 32,
		Medium64x64 = 64,
		High128x128 = 128,
		Ultra256x256 = 256,
	}

	internal sealed class CloudMapResolutionParameter : VolumeParameter<CloudMapResolution>
	{

		public CloudMapResolutionParameter(CloudMapResolution value, bool overrideState = false) { }

	}

	internal enum CloudPresets
	{
		Sparse = 0,
		Cloudy = 1,
		Overcast = 2,
		Stormy = 3,
		Custom = 4,
	}

	internal sealed class CloudPresetsParameter : VolumeParameter<CloudPresets>
	{

		public CloudPresetsParameter(CloudPresets value, bool overrideState = false) { }

	}

	internal enum CloudShadowResolution
	{
		VeryLow64 = 64,
		Low128 = 128,
		Medium256 = 256,
		High512 = 512,
		Ultra1024 = 1024,
	}

	internal sealed class CloudShadowResolutionParameter : VolumeParameter<CloudShadowResolution>
	{

		public CloudShadowResolutionParameter(CloudShadowResolution value, bool overrideState = false) { }

	}

	private enum Version
	{
		Initial = 0,
		GlobalWind = 1,
		ShapeOffset = 2,
		Count = 3,
	}

	public const int CloudShadowResolutionCount = 5; //Field offset: 0x0
	private static readonly MigrationDescription<Version, VolumetricClouds> k_Migration; //Field offset: 0x0
	[Tooltip("Enable/Disable the volumetric clouds effect.")]
	public BoolParameter enable; //Field offset: 0x38
	[Tooltip("When enabled, clouds are part of the scene and you can interact with them. This means you can move around and inside the clouds, they can appear between the Camera and other GameObjects, and the Camera's clipping planes affect the clouds. When disabled, the clouds are part of the skybox. This means the clouds and their shadows appear relative to the Camera and always appear behind geometry.")]
	public BoolParameter localClouds; //Field offset: 0x40
	[Tooltip("Controls the curvature of the cloud volume which defines the distance at which the clouds intersect with the horizon.")]
	public ClampedFloatParameter earthCurvature; //Field offset: 0x48
	[Tooltip("Tiling (x,y) of the cloud map.")]
	public Vector2Parameter cloudTiling; //Field offset: 0x50
	[Tooltip("Offset (x,y) of the cloud map.")]
	public Vector2Parameter cloudOffset; //Field offset: 0x58
	[Tooltip("Controls the altitude of the bottom of the volumetric clouds volume in meters.")]
	public MinFloatParameter bottomAltitude; //Field offset: 0x60
	[Tooltip("Controls the size of the volumetric clouds volume in meters.")]
	public MinFloatParameter altitudeRange; //Field offset: 0x68
	[Tooltip("Controls the mode in which the clouds fade in when close to the camera's near plane.")]
	public CloudFadeInModeParameter fadeInMode; //Field offset: 0x70
	[Tooltip("Controls the minimal distance at which clouds start appearing.")]
	public MinFloatParameter fadeInStart; //Field offset: 0x78
	[Tooltip("Controls the distance that it takes for the clouds to reach their complete density.")]
	public MinFloatParameter fadeInDistance; //Field offset: 0x80
	[Tooltip("Controls the number of steps when evaluating the clouds' transmittance. A higher value may lead to a lower noise level and longer view distance, but at a higher cost.")]
	public ClampedIntParameter numPrimarySteps; //Field offset: 0x88
	[Tooltip("Controls the number of steps when evaluating the clouds' lighting. A higher value will lead to smoother lighting and improved self-shadowing, but at a higher cost.")]
	public ClampedIntParameter numLightSteps; //Field offset: 0x90
	[Tooltip("Specifies the cloud map - Coverage (R), Rain (G), Type (B).")]
	public TextureParameter cloudMap; //Field offset: 0x98
	[Tooltip("Specifies the lookup table for the clouds - Profile Coverage (R), Erosion (G), Ambient Occlusion (B).")]
	public TextureParameter cloudLut; //Field offset: 0xA0
	[Tooltip("Specifies the cloud control Mode: Simple, Advanced or Manual.")]
	public CloudControlParameter cloudControl; //Field offset: 0xA8
	[FormerlySerializedAs("cloudPreset")]
	[SerializeField]
	private CloudPresetsParameter m_CloudPreset; //Field offset: 0xB0
	[Tooltip("Specifies the lower cloud layer distribution in the advanced mode.")]
	public TextureParameter cumulusMap; //Field offset: 0xB8
	[Tooltip("Overrides the coverage of the lower cloud layer specified in the cumulus map in the advanced mode.")]
	public ClampedFloatParameter cumulusMapMultiplier; //Field offset: 0xC0
	[Tooltip("Specifies the higher cloud layer distribution in the advanced mode.")]
	public TextureParameter altoStratusMap; //Field offset: 0xC8
	[Tooltip("Overrides the coverage of the higher cloud layer specified in the alto stratus map in the advanced mode.")]
	public ClampedFloatParameter altoStratusMapMultiplier; //Field offset: 0xD0
	[Tooltip("Specifies the anvil shaped clouds distribution in the advanced mode.")]
	public TextureParameter cumulonimbusMap; //Field offset: 0xD8
	[Tooltip("Overrides the coverage of the anvil shaped clouds specified in the cumulonimbus map in the advanced mode.")]
	public ClampedFloatParameter cumulonimbusMapMultiplier; //Field offset: 0xE0
	[Tooltip("Specifies the rain distribution in the advanced mode.")]
	public TextureParameter rainMap; //Field offset: 0xE8
	[Tooltip("Specifies the internal texture resolution used for the cloud map in the advanced mode. A lower value will lead to higher performance, but less precise cloud type transitions.")]
	public CloudMapResolutionParameter cloudMapResolution; //Field offset: 0xF0
	[Tooltip("Controls the density (Y axis) of the volumetric clouds as a function of the height (X Axis) inside the cloud volume.")]
	public AnimationCurveParameter densityCurve; //Field offset: 0xF8
	[Tooltip("Controls the erosion (Y axis) of the volumetric clouds as a function of the height (X Axis) inside the cloud volume.")]
	public AnimationCurveParameter erosionCurve; //Field offset: 0x100
	[Tooltip("Controls the ambient occlusion (Y axis) of the volumetric clouds as a function of the height (X Axis) inside the cloud volume.")]
	public AnimationCurveParameter ambientOcclusionCurve; //Field offset: 0x108
	[Tooltip("Specifies the tint of the cloud scattering color.")]
	public ColorParameter scatteringTint; //Field offset: 0x110
	[AdditionalProperty]
	[Tooltip("Controls the amount of local scattering in the clouds. A higher value may produce a more powdery or diffused aspect.")]
	public ClampedFloatParameter powderEffectIntensity; //Field offset: 0x118
	[AdditionalProperty]
	[Tooltip("Controls the amount of multi-scattering inside the cloud.")]
	public ClampedFloatParameter multiScattering; //Field offset: 0x120
	[Tooltip("Controls the global density of the cloud volume.")]
	public ClampedFloatParameter densityMultiplier; //Field offset: 0x128
	[Tooltip("Controls the larger noise passing through the cloud coverage. A higher value will yield less cloud coverage and smaller clouds.")]
	public ClampedFloatParameter shapeFactor; //Field offset: 0x130
	[Tooltip("Controls the size of the larger noise passing through the cloud coverage.")]
	public MinFloatParameter shapeScale; //Field offset: 0x138
	[Tooltip("Controls the world space offset applied when evaluating the larger noise passing through the cloud coverage.")]
	public Vector3Parameter shapeOffset; //Field offset: 0x140
	[Tooltip("Controls the smaller noise on the edge of the clouds. A higher value will erode clouds more significantly.")]
	public ClampedFloatParameter erosionFactor; //Field offset: 0x148
	[Tooltip("Controls the size of the smaller noise passing through the cloud coverage.")]
	public MinFloatParameter erosionScale; //Field offset: 0x150
	[AdditionalProperty]
	[Tooltip("Controls the type of noise used to generate the smaller noise passing through the cloud coverage.")]
	public CloudErosionNoiseParameter erosionNoiseType; //Field offset: 0x158
	[Tooltip("Controls the influence of the light probes on the cloud volume. A lower value will suppress the ambient light and produce darker clouds overall.")]
	public ClampedFloatParameter ambientLightProbeDimmer; //Field offset: 0x160
	[Tooltip("Controls the influence of the sun light on the cloud volume. A lower value will suppress the sun light and produce darker clouds overall.")]
	public ClampedFloatParameter sunLightDimmer; //Field offset: 0x168
	[AdditionalProperty]
	[Tooltip("Controls how much Erosion Factor is taken into account when computing ambient occlusion. The Erosion Factor parameter is editable in the custom preset, Advanced and Manual Modes.")]
	public ClampedFloatParameter erosionOcclusion; //Field offset: 0x170
	[Tooltip("Sets the global horizontal wind speed in kilometers per hour.\nThis value can be relative to the Global Wind Speed defined in the Visual Environment.")]
	public WindSpeedParameter globalWindSpeed; //Field offset: 0x178
	[Tooltip("Controls the orientation of the wind relative to the X world vector.\nThis value can be relative to the Global Wind Orientation defined in the Visual Environment.")]
	public WindOrientationParameter orientation; //Field offset: 0x180
	[AdditionalProperty]
	[Tooltip("Controls the intensity of the wind-based altitude distortion of the clouds.")]
	public ClampedFloatParameter altitudeDistortion; //Field offset: 0x188
	[AdditionalProperty]
	[Tooltip("Controls the multiplier to the speed of the cloud map.")]
	public ClampedFloatParameter cloudMapSpeedMultiplier; //Field offset: 0x190
	[AdditionalProperty]
	[Tooltip("Controls the multiplier to the speed of the larger cloud shapes.")]
	public ClampedFloatParameter shapeSpeedMultiplier; //Field offset: 0x198
	[AdditionalProperty]
	[Tooltip("Controls the multiplier to the speed of the erosion cloud shapes.")]
	public ClampedFloatParameter erosionSpeedMultiplier; //Field offset: 0x1A0
	[AdditionalProperty]
	[Tooltip("Controls the vertical wind speed of the larger cloud shapes.")]
	public FloatParameter verticalShapeWindSpeed; //Field offset: 0x1A8
	[AdditionalProperty]
	[Tooltip("Controls the vertical wind speed of the erosion cloud shapes.")]
	public FloatParameter verticalErosionWindSpeed; //Field offset: 0x1B0
	[Tooltip("Temporal accumulation increases the visual quality of clouds by decreasing the noise. A higher value will give you better quality but can create ghosting.")]
	public ClampedFloatParameter temporalAccumulationFactor; //Field offset: 0x1B8
	[Tooltip("Enable/Disable the volumetric clouds ghosting reduction. When enabled, reduces significantly the ghosting of the volumetric clouds, but may introduce some flickering at lower temporal accumulation factors.")]
	public BoolParameter ghostingReduction; //Field offset: 0x1C0
	[Tooltip("Specifies the strength of the perceptual blending for the volumetric clouds. This value should be treated as flag and only be set to 0.0 or 1.0.")]
	public ClampedFloatParameter perceptualBlending; //Field offset: 0x1C8
	[Tooltip("Enable/Disable the volumetric clouds shadow. This will override the cookie of your directional light and the cloud layer shadow (if active).")]
	public BoolParameter shadows; //Field offset: 0x1D0
	[Tooltip("Specifies the resolution of the volumetric clouds shadow map.")]
	public CloudShadowResolutionParameter shadowResolution; //Field offset: 0x1D8
	[Tooltip("Controls the vertical offset applied to compute the volumetric clouds shadow in meters. To have accurate results, enter the average height at which the volumetric clouds shadow is received.")]
	public FloatParameter shadowPlaneHeightOffset; //Field offset: 0x1E0
	[AdditionalProperty]
	[Tooltip("Sets the size of the area covered by shadow around the camera.")]
	public MinFloatParameter shadowDistance; //Field offset: 0x1E8
	[AdditionalProperty]
	[Tooltip("Controls the opacity of the volumetric clouds shadow.")]
	public ClampedFloatParameter shadowOpacity; //Field offset: 0x1F0
	[AdditionalProperty]
	[Tooltip("Controls the shadow opacity when outside the area covered by the volumetric clouds shadow.")]
	public ClampedFloatParameter shadowOpacityFallback; //Field offset: 0x1F8
	[SerializeField]
	private Version m_Version; //Field offset: 0x200
	[FormerlySerializedAs("globalWindSpeed")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private MinFloatParameter m_ObsoleteWindSpeed; //Field offset: 0x208
	[FormerlySerializedAs("orientation")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private ClampedFloatParameter m_ObsoleteOrientation; //Field offset: 0x210
	[FormerlySerializedAs("shapeOffsetX")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private FloatParameter m_ObsoleteShapeOffsetX; //Field offset: 0x218
	[FormerlySerializedAs("shapeOffsetY")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private FloatParameter m_ObsoleteShapeOffsetY; //Field offset: 0x220
	[FormerlySerializedAs("shapeOffsetZ")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private FloatParameter m_ObsoleteShapeOffsetZ; //Field offset: 0x228

	public CloudPresets cloudPreset
	{
		 get { } //Length: 45
		 set { } //Length: 57
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.VolumetricClouds.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	private static VolumetricClouds() { }

	private VolumetricClouds() { }

	private void ApplyCurrentCloudPreset() { }

	private void Awake() { }

	public CloudPresets get_cloudPreset() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void set_cloudPreset(CloudPresets value) { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.VolumetricClouds.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.VolumetricClouds.Version>.set_version(Version value) { }

}

