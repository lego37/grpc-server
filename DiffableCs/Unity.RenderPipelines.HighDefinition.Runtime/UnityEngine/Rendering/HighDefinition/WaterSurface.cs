namespace UnityEngine.Rendering.HighDefinition;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class WaterSurface : MonoBehaviour
{
	internal enum WaterCausticsResolution
	{
		Caustics256 = 256,
		Caustics512 = 512,
		Caustics1024 = 1024,
	}

	internal static HashSet<WaterSurface> instances; //Field offset: 0x0
	internal static WaterSurface[] instancesAsArray; //Field offset: 0x8
	internal static int instanceCount; //Field offset: 0x10
	public WaterSurfaceType surfaceType; //Field offset: 0x20
	public WaterGeometryType geometryType; //Field offset: 0x24
	public Mesh mesh; //Field offset: 0x28
	public bool cpuSimulation; //Field offset: 0x30
	public bool cpuFullResolution; //Field offset: 0x31
	public bool cpuEvaluateRipples; //Field offset: 0x32
	public float timeMultiplier; //Field offset: 0x34
	[Tooltip(null)]
	public float repetitionSize; //Field offset: 0x38
	public float largeWindSpeed; //Field offset: 0x3C
	public float largeWindOrientationValue; //Field offset: 0x40
	public float largeCurrentSpeedValue; //Field offset: 0x44
	public float largeCurrentOrientationValue; //Field offset: 0x48
	public float largeChaos; //Field offset: 0x4C
	public float largeBand0Multiplier; //Field offset: 0x50
	public bool largeBand0FadeToggle; //Field offset: 0x54
	[Tooltip(null)]
	public float largeBand0FadeStart; //Field offset: 0x58
	[Tooltip(null)]
	public float largeBand0FadeDistance; //Field offset: 0x5C
	[Tooltip(null)]
	public float largeBand1Multiplier; //Field offset: 0x60
	[Tooltip(null)]
	public bool largeBand1FadeToggle; //Field offset: 0x64
	[Tooltip(null)]
	public float largeBand1FadeStart; //Field offset: 0x68
	[Tooltip(null)]
	public float largeBand1FadeDistance; //Field offset: 0x6C
	public bool ripples; //Field offset: 0x70
	[Tooltip(null)]
	public float ripplesWindSpeed; //Field offset: 0x74
	[Tooltip(null)]
	public WaterPropertyOverrideMode ripplesWindOrientationMode; //Field offset: 0x78
	[Tooltip(null)]
	public float ripplesWindOrientationValue; //Field offset: 0x7C
	[Tooltip(null)]
	public WaterPropertyOverrideMode ripplesCurrentMode; //Field offset: 0x80
	[Tooltip(null)]
	public float ripplesCurrentSpeedValue; //Field offset: 0x84
	[Tooltip(null)]
	public float ripplesCurrentOrientationValue; //Field offset: 0x88
	[Tooltip(null)]
	public float ripplesChaos; //Field offset: 0x8C
	[Tooltip(null)]
	public bool ripplesFadeToggle; //Field offset: 0x90
	[Tooltip(null)]
	public float ripplesFadeStart; //Field offset: 0x94
	[Tooltip(null)]
	public float ripplesFadeDistance; //Field offset: 0x98
	public Material customMaterial; //Field offset: 0xA0
	[Tooltip(null)]
	public float startSmoothness; //Field offset: 0xA8
	[Tooltip(null)]
	public float endSmoothness; //Field offset: 0xAC
	[Tooltip(null)]
	public float smoothnessFadeStart; //Field offset: 0xB0
	[Tooltip(null)]
	public float smoothnessFadeDistance; //Field offset: 0xB4
	[ColorUsage(False)]
	[Tooltip("Sets the color that is used to simulate the under-water refraction.")]
	public Color refractionColor; //Field offset: 0xB8
	[Tooltip("Controls the maximum distance in meters used to clamp the under water refraction depth. Higher value increases the distortion amount.")]
	public float maxRefractionDistance; //Field offset: 0xC8
	[Tooltip("Controls the approximative distance in meters that the camera can perceive through a water surface. This distance can vary widely depending on the intensity of the light the object receives.")]
	public float absorptionDistance; //Field offset: 0xCC
	[ColorUsage(False)]
	[Tooltip("Sets the color that is used to simulate the under-water scattering.")]
	public Color scatteringColor; //Field offset: 0xD0
	[Tooltip("Controls the intensity of the height based scattering. The higher the vertical displacement, the more the water receives scattering. This can be adjusted for artistic purposes.")]
	public float ambientScattering; //Field offset: 0xE0
	[Tooltip("Controls the intensity of the height based scattering. The higher the vertical displacement, the more the water receives scattering. This can be adjusted for artistic purposes.")]
	public float heightScattering; //Field offset: 0xE4
	[Tooltip("Controls the intensity of the displacement based scattering. The bigger horizontal displacement, the more the water receives scattering. This can be adjusted for artistic purposes.")]
	public float displacementScattering; //Field offset: 0xE8
	[Tooltip("Controls the intensity of the direct light scattering on the tip of the waves. The effect is more perceivable at grazing angles.")]
	public float directLightTipScattering; //Field offset: 0xEC
	[Tooltip("Controls the intensity of the direct light scattering on the body of the waves. The effect is more perceivable at grazing angles.")]
	public float directLightBodyScattering; //Field offset: 0xF0
	[Tooltip("When enabled, the water surface will render caustics.")]
	public bool caustics; //Field offset: 0xF4
	[Tooltip("Sets the intensity of the under-water caustics.")]
	public float causticsIntensity; //Field offset: 0xF8
	[Tooltip("Sets the vertical blending distance for the water caustics.")]
	public float causticsPlaneBlendDistance; //Field offset: 0xFC
	[Tooltip("Specifies the resolution at which the water caustics are rendered (simulation only).")]
	public WaterCausticsResolution causticsResolution; //Field offset: 0x100
	[Tooltip("Controls which band is used for the caustics evaluation.")]
	public int causticsBand; //Field offset: 0x104
	public float virtualPlaneDistance; //Field offset: 0x108
	[Tooltip(null)]
	public bool foam; //Field offset: 0x10C
	[Tooltip("Controls the simulation foam amount. Higher values generate larger foam patches. Foam presence is highly dependent on the wind speed and chopiness values.")]
	public float simulationFoamAmount; //Field offset: 0x110
	[Tooltip("Controls the life span of the surface foam. A higher value will cause the foam to persist longer and leave a trail.")]
	public float simulationFoamDrag; //Field offset: 0x114
	[Tooltip("Controls the surface foam smoothness.")]
	public float simulationFoamSmoothness; //Field offset: 0x118
	public Texture2D foamMask; //Field offset: 0x120
	[Tooltip("Sets the extent of the foam mask in meters.")]
	public Vector2 foamMaskExtent; //Field offset: 0x128
	[Tooltip("Sets the offset of the foam mask in meters.")]
	public Vector2 foamMaskOffset; //Field offset: 0x130
	public AnimationCurve windFoamCurve; //Field offset: 0x138
	[Tooltip("Set the texture used to attenuate or suppress the simulation foam.")]
	public Texture2D foamTexture; //Field offset: 0x140
	[Tooltip("Set the per meter tiling for the foam texture.")]
	public float foamTextureTiling; //Field offset: 0x148
	public Texture2D waterMask; //Field offset: 0x150
	[Tooltip("Sets the extent of the water mask in meters.")]
	public Vector2 waterMaskExtent; //Field offset: 0x158
	[Tooltip("Sets the offset of the water mask in meters.")]
	public Vector2 waterMaskOffset; //Field offset: 0x160
	[Tooltip("Specifies the decal layers that affect the water surface.")]
	public DecalLayerEnum decalLayerMask; //Field offset: 0x168
	[Tooltip("Specifies the light layers that affect the water surface.")]
	public LightLayerEnum lightLayerMask; //Field offset: 0x16C
	[Tooltip("When enabled, HDRP will apply a fog and color shift to the final image when the camera is under the surface. This feature has a cost even when the camera is above the water surface.")]
	public bool underWater; //Field offset: 0x170
	[Tooltip("Sets a box collider that will be used to define the volume where the under water effect is applied for non infinite surfaces.")]
	public BoxCollider volumeBounds; //Field offset: 0x178
	[Tooltip("Sets maximum depth at which the under water effect is evaluated for infinite surfaces.")]
	public float volumeDepth; //Field offset: 0x180
	[Tooltip("Sets a priority value that is used to define which surface should be considered for under water rendering in the case of multiple overlapping surfaces.")]
	public int volumePrority; //Field offset: 0x184
	[Tooltip("Sets a vertical distance to the water surface at which the blending between above and under water starts.")]
	public float transitionSize; //Field offset: 0x188
	[Tooltip("Sets the multiplier for the  Absorption Distance when the camera is under water. A value of 2.0 means you will see twice as far underwater.")]
	public float absorbtionDistanceMultiplier; //Field offset: 0x18C
	internal WaterSimulationResources simulation; //Field offset: 0x190

	private static WaterSurface() { }

	public WaterSurface() { }

	private void Awake() { }

	internal void CheckResources(int bandResolution, int bandCount, bool cpuSimActive, out bool gpuSpectrumValid, out bool cpuSpectrumValid, out bool historyValid) { }

	private WaterRenderingParameters EvaluateRenderingParams(WaterSurfaceType type) { }

	private WaterSpectrumParameters EvaluateSpectrumParams(WaterSurfaceType type) { }

	public bool FillWaterSearchData(ref WaterSimSearchData wsd) { }

	public bool FindWaterSurfaceHeight(WaterSearchParameters wsp, out WaterSearchResult wsr) { }

	public WaterSimulationResolution GetSimulationResolutionCPU() { }

	internal bool IsInfinite() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal static void RegisterInstance(WaterSurface surface) { }

	private bool SpectrumParametersAreValid(WaterSpectrumParameters spectrum) { }

	private void Start() { }

	internal static void UnregisterInstance(WaterSurface surface) { }

}

