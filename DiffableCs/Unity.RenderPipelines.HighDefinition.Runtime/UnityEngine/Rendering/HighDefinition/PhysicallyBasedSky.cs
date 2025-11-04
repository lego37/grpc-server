namespace UnityEngine.Rendering.HighDefinition;

[SkyUniqueID(4)]
[VolumeComponentMenuForRenderPipeline("Sky/Physically Based Sky", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class PhysicallyBasedSky : SkySettings, IVersionable<Version>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__76_0(PhysicallyBasedSky p) { }

	}

	internal enum Version
	{
		Initial = 0,
		TypeEnum = 1,
	}

	private const float k_DefaultEarthRadius = 6378100; //Field offset: 0x0
	private const float k_DefaultAirScatteringR = 5,8E-06; //Field offset: 0x0
	private const float k_DefaultAirScatteringG = 1,35E-05; //Field offset: 0x0
	private const float k_DefaultAirScatteringB = 3,3099997E-05; //Field offset: 0x0
	private const float k_DefaultAirScaleHeight = 8000; //Field offset: 0x0
	private const float k_DefaultAirAlbedoR = 0,9; //Field offset: 0x0
	private const float k_DefaultAirAlbedoG = 0,9; //Field offset: 0x0
	private const float k_DefaultAirAlbedoB = 1; //Field offset: 0x0
	private const float k_DefaultAerosolScaleHeight = 1200; //Field offset: 0x0
	private static readonly float k_DefaultAerosolMaximumAltitude; //Field offset: 0x0
	protected static readonly MigrationDescription<Version, PhysicallyBasedSky> k_Migration; //Field offset: 0x8
	public PhysicallyBasedSkyModelParameter type; //Field offset: 0x88
	[Tooltip("When enabled, you can define the planet in terms of a world-space position and radius. Otherwise, the planet is always below the Camera in the world-space x-z plane.")]
	public BoolParameter sphericalMode; //Field offset: 0x90
	[Tooltip("Sets the world-space y coordinate of the planet's sea level in meters.")]
	public FloatParameter seaLevel; //Field offset: 0x98
	[Tooltip("Sets the radius of the planet in meters. This is distance from the center of the planet to the sea level.")]
	public MinFloatParameter planetaryRadius; //Field offset: 0xA0
	[Tooltip("Sets the world-space position of the planet's center in meters.")]
	public Vector3Parameter planetCenterPosition; //Field offset: 0xA8
	[Tooltip("Controls the red color channel opacity of air at the point in the sky directly above the observer (zenith).")]
	public ClampedFloatParameter airDensityR; //Field offset: 0xB0
	[Tooltip("Controls the green color channel opacity of air at the point in the sky directly above the observer (zenith).")]
	public ClampedFloatParameter airDensityG; //Field offset: 0xB8
	[Tooltip("Controls the blue color channel opacity of air at the point in the sky directly above the observer (zenith).")]
	public ClampedFloatParameter airDensityB; //Field offset: 0xC0
	[Tooltip("Specifies the color that HDRP tints the air to. This controls the single scattering albedo of air molecules (per color channel). A value of 0 results in absorbing molecules, and a value of 1 results in scattering ones.")]
	public ColorParameter airTint; //Field offset: 0xC8
	[Tooltip("Sets the depth, in meters, of the atmospheric layer, from sea level, composed of air particles. Controls the rate of height-based density falloff.")]
	public MinFloatParameter airMaximumAltitude; //Field offset: 0xD0
	[Tooltip("Controls the opacity of aerosols at the point in the sky directly above the observer (zenith).")]
	public ClampedFloatParameter aerosolDensity; //Field offset: 0xD8
	[Tooltip("Specifies the color that HDRP tints aerosols to. This controls the single scattering albedo of aerosol molecules (per color channel). A value of 0 results in absorbing molecules, and a value of 1 results in scattering ones.")]
	public ColorParameter aerosolTint; //Field offset: 0xE0
	[Tooltip("Sets the depth, in meters, of the atmospheric layer, from sea level, composed of aerosol particles. Controls the rate of height-based density falloff.")]
	public MinFloatParameter aerosolMaximumAltitude; //Field offset: 0xE8
	[Tooltip("Controls the direction of anisotropy. Set this to a positive value for forward scattering, a negative value for backward scattering, or 0 for isotropic scattering.")]
	public ClampedFloatParameter aerosolAnisotropy; //Field offset: 0xF0
	[Tooltip("Specifies a color that HDRP uses to tint the Ground Color Texture.")]
	public ColorParameter groundTint; //Field offset: 0xF8
	[Tooltip("Specifies a Texture that represents the planet's surface. Does not affect the precomputation.")]
	public CubemapParameter groundColorTexture; //Field offset: 0x100
	[Tooltip("Specifies a Texture that represents the emissive areas of the planet's surface. Does not affect the precomputation.")]
	public CubemapParameter groundEmissionTexture; //Field offset: 0x108
	[Tooltip("Sets the multiplier that HDRP applies to the Ground Emission Texture.")]
	public MinFloatParameter groundEmissionMultiplier; //Field offset: 0x110
	[Tooltip("Sets the orientation of the planet. Does not affect the precomputation.")]
	public Vector3Parameter planetRotation; //Field offset: 0x118
	[Tooltip("Specifies a Texture that represents the emissive areas of space. Does not affect the precomputation.")]
	public CubemapParameter spaceEmissionTexture; //Field offset: 0x120
	[Tooltip("Sets the multiplier that HDRP applies to the Space Emission Texture. Does not affect the precomputation.")]
	public MinFloatParameter spaceEmissionMultiplier; //Field offset: 0x128
	[Tooltip("Sets the orientation of space. Does not affect the precomputation.")]
	public Vector3Parameter spaceRotation; //Field offset: 0x130
	[Tooltip("Controls the saturation of the sky color. Does not affect the precomputation.")]
	public ClampedFloatParameter colorSaturation; //Field offset: 0x138
	[Tooltip("Controls the saturation of the sky opacity. Does not affect the precomputation.")]
	public ClampedFloatParameter alphaSaturation; //Field offset: 0x140
	[Tooltip("Sets the multiplier that HDRP applies to the opacity of the sky. Does not affect the precomputation.")]
	public ClampedFloatParameter alphaMultiplier; //Field offset: 0x148
	[Tooltip("Specifies a color that HDRP uses to tint the sky at the horizon. Does not affect the precomputation.")]
	public ColorParameter horizonTint; //Field offset: 0x150
	[Tooltip("Specifies a color that HDRP uses to tint the point in the sky directly above the observer (the zenith). Does not affect the precomputation.")]
	public ColorParameter zenithTint; //Field offset: 0x158
	[Tooltip("Controls how HDRP blends between the Horizon Tint and Zenith Tint. Does not affect the precomputation.")]
	public ClampedFloatParameter horizonZenithShift; //Field offset: 0x160
	[Obsolete("Obsolete parameter, will be removed in 2023.3")]
	[SerializeField]
	public ClampedIntParameter numberOfBounces; //Field offset: 0x168
	[SerializeField]
	private Version m_SkyVersion; //Field offset: 0x170
	[FormerlySerializedAs("earthPreset")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private BoolParameter m_ObsoleteEarthPreset; //Field offset: 0x178

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.PhysicallyBasedSky.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	private static PhysicallyBasedSky() { }

	private PhysicallyBasedSky() { }

	private void Awake() { }

	private static float ChapmanHorizontal(float z) { }

	private static float ChapmanUpperApprox(float z, float cosTheta) { }

	private static Vector3 ComputeAtmosphericOpticalDepth(float airScaleHeight, float aerosolScaleHeight, in Vector3 airExtinctionCoefficient, float aerosolExtinctionCoefficient, float R, float r, float cosTheta, bool alwaysAboveHorizon = false) { }

	private static float ComputeCosineOfHorizonAngle(float r, float R) { }

	internal static Vector3 EvaluateAtmosphericAttenuation(float airScaleHeight, float aerosolScaleHeight, in Vector3 airExtinctionCoefficient, float aerosolExtinctionCoefficient, in Vector3 C, float R, in Vector3 L, in Vector3 X) { }

	internal virtual Vector3 EvaluateAtmosphericAttenuation(Vector3 sunDirection, Vector3 cameraPosition) { }

	internal static float ExtinctionFromZenithOpacityAndScaleHeight(float alpha, float H) { }

	internal float GetAerosolAnisotropy() { }

	internal float GetAerosolExtinctionCoefficient() { }

	internal float GetAerosolScaleHeight() { }

	internal Vector3 GetAerosolScatteringCoefficient() { }

	internal Vector3 GetAirAlbedo() { }

	internal Vector3 GetAirExtinctionCoefficient() { }

	internal float GetAirScaleHeight() { }

	internal Vector3 GetAirScatteringCoefficient() { }

	public virtual int GetHashCode(Camera camera) { }

	public virtual int GetHashCode() { }

	internal float GetMaximumAltitude() { }

	internal float GetPlanetaryRadius() { }

	internal Vector3 GetPlanetCenterPosition(Vector3 camPosWS) { }

	internal int GetPrecomputationHashCode() { }

	public virtual Type GetSkyRendererType() { }

	internal static float LayerDepthFromScaleHeight(float H) { }

	private static float Rcp(float x) { }

	private static float Rsqrt(float x) { }

	private static float Saturate(float x) { }

	internal static float ScaleHeightFromLayerDepth(float d) { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.PhysicallyBasedSky.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.PhysicallyBasedSky.Version>.set_version(Version value) { }

	internal static float ZenithOpacityFromExtinctionAndScaleHeight(float ext, float H) { }

}

