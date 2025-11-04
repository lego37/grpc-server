namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Lighting/Screen Space Reflection", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class ScreenSpaceReflection : VolumeComponentWithQuality
{
	[Tooltip("Enable Screen Space Reflections.")]
	public BoolParameter enabled; //Field offset: 0x40
	[Tooltip("Enable Transparent Screen Space Reflections.")]
	public BoolParameter enabledTransparent; //Field offset: 0x48
	[Tooltip("Controls the casting technique used to evaluate the effect.")]
	public RayCastingModeParameter tracing; //Field offset: 0x50
	[FormerlySerializedAs("minSmoothness")]
	[SerializeField]
	private ClampedFloatParameter m_MinSmoothness; //Field offset: 0x58
	[FormerlySerializedAs("smoothnessFadeStart")]
	[SerializeField]
	private ClampedFloatParameter m_SmoothnessFadeStart; //Field offset: 0x60
	public BoolParameter reflectSky; //Field offset: 0x68
	public SSRAlgoParameter usedAlgorithm; //Field offset: 0x70
	public ClampedFloatParameter depthBufferThickness; //Field offset: 0x78
	public ClampedFloatParameter screenFadeDistance; //Field offset: 0x80
	public ClampedFloatParameter accumulationFactor; //Field offset: 0x88
	[AdditionalProperty]
	public ClampedFloatParameter biasFactor; //Field offset: 0x90
	[AdditionalProperty]
	public FloatParameter speedRejectionParam; //Field offset: 0x98
	[AdditionalProperty]
	public ClampedFloatParameter speedRejectionScalerFactor; //Field offset: 0xA0
	[AdditionalProperty]
	public BoolParameter speedSmoothReject; //Field offset: 0xA8
	[AdditionalProperty]
	public BoolParameter speedSurfaceOnly; //Field offset: 0xB0
	[AdditionalProperty]
	public BoolParameter speedTargetOnly; //Field offset: 0xB8
	public BoolParameter enableWorldSpeedRejection; //Field offset: 0xC0
	[FormerlySerializedAs("rayMaxIterations")]
	[SerializeField]
	private MinIntParameter m_RayMaxIterations; //Field offset: 0xC8
	[AdditionalProperty]
	[FormerlySerializedAs("fallbackHierachy")]
	public RayTracingFallbackHierachyParameter rayMiss; //Field offset: 0xD0
	[AdditionalProperty]
	public RayTracingFallbackHierachyParameter lastBounceFallbackHierarchy; //Field offset: 0xD8
	[AdditionalProperty]
	[Tooltip("Controls the dimmer applied to the ambient and legacy light probes.")]
	public ClampedFloatParameter ambientProbeDimmer; //Field offset: 0xE0
	public LayerMaskParameter layerMask; //Field offset: 0xE8
	public ClampedIntParameter textureLodBias; //Field offset: 0xF0
	[FormerlySerializedAs("rayLength")]
	[SerializeField]
	private MinFloatParameter m_RayLength; //Field offset: 0xF8
	[FormerlySerializedAs("clampValue")]
	[SerializeField]
	[Tooltip("Clamps the exposed intensity, this only affects reflections on opaque objects.")]
	private ClampedFloatParameter m_ClampValue; //Field offset: 0x100
	[FormerlySerializedAs("denoise")]
	[SerializeField]
	[Tooltip("Denoise the ray-traced reflection.")]
	private BoolParameter m_Denoise; //Field offset: 0x108
	[FormerlySerializedAs("denoiserRadius")]
	[SerializeField]
	[Tooltip("Controls the radius of the ray traced reflection denoiser.")]
	private ClampedIntParameter m_DenoiserRadius; //Field offset: 0x110
	[SerializeField]
	[Tooltip("Denoiser affects smooth surfaces.")]
	private BoolParameter m_AffectSmoothSurfaces; //Field offset: 0x118
	public RayTracingModeParameter mode; //Field offset: 0x120
	[FormerlySerializedAs("fullResolution")]
	[SerializeField]
	[Tooltip("Full Resolution")]
	private BoolParameter m_FullResolution; //Field offset: 0x128
	public ClampedIntParameter sampleCount; //Field offset: 0x130
	public ClampedIntParameter bounceCount; //Field offset: 0x138
	[FormerlySerializedAs("rayMaxIterations")]
	[SerializeField]
	private MinIntParameter m_RayMaxIterationsRT; //Field offset: 0x140

	public bool affectSmoothSurfaces
	{
		 get { } //Length: 169
		 set { } //Length: 42
	}

	public float clampValue
	{
		 get { } //Length: 167
		 set { } //Length: 42
	}

	public bool denoise
	{
		 get { } //Length: 169
		 set { } //Length: 42
	}

	public int denoiserRadius
	{
		 get { } //Length: 165
		 set { } //Length: 42
	}

	public bool fullResolution
	{
		 get { } //Length: 155
		 set { } //Length: 42
	}

	public float minSmoothness
	{
		 get { } //Length: 192
		 set { } //Length: 39
	}

	public float rayLength
	{
		 get { } //Length: 167
		 set { } //Length: 42
	}

	public int rayMaxIterations
	{
		 get { } //Length: 148
		 set { } //Length: 42
	}

	public int rayMaxIterationsRT
	{
		 get { } //Length: 151
		 set { } //Length: 42
	}

	public float smoothnessFadeStart
	{
		 get { } //Length: 192
		 set { } //Length: 39
	}

	public ScreenSpaceReflection() { }

	public bool get_affectSmoothSurfaces() { }

	public float get_clampValue() { }

	public bool get_denoise() { }

	public int get_denoiserRadius() { }

	public bool get_fullResolution() { }

	public float get_minSmoothness() { }

	public float get_rayLength() { }

	public int get_rayMaxIterations() { }

	public int get_rayMaxIterationsRT() { }

	public float get_smoothnessFadeStart() { }

	internal static bool RayTracingActive(ScreenSpaceReflection volume) { }

	public void set_affectSmoothSurfaces(bool value) { }

	public void set_clampValue(float value) { }

	public void set_denoise(bool value) { }

	public void set_denoiserRadius(int value) { }

	public void set_fullResolution(bool value) { }

	public void set_minSmoothness(float value) { }

	public void set_rayLength(float value) { }

	public void set_rayMaxIterations(int value) { }

	public void set_rayMaxIterationsRT(int value) { }

	public void set_smoothnessFadeStart(float value) { }

	private bool UsesRayTracing() { }

	private bool UsesRayTracingQualityMode() { }

}

