namespace UnityEngine.Rendering.HighDefinition;

public abstract class SkySettings : VolumeComponent
{
	private static Dictionary<Type, Int32> skyUniqueIDs; //Field offset: 0x0
	[Tooltip("Sets the rotation of the sky.")]
	public ClampedFloatParameter rotation; //Field offset: 0x38
	[Tooltip("Specifies the intensity mode HDRP uses for the sky.")]
	public SkyIntensityParameter skyIntensityMode; //Field offset: 0x40
	[Tooltip("Sets the exposure of the sky in EV.")]
	public FloatParameter exposure; //Field offset: 0x48
	[Tooltip("Sets the intensity multiplier for the sky.")]
	public MinFloatParameter multiplier; //Field offset: 0x50
	[Tooltip("Informative helper that displays the relative intensity (in Lux) for the current HDR texture set in HDRI Sky.")]
	public MinFloatParameter upperHemisphereLuxValue; //Field offset: 0x58
	[Tooltip("Informative helper that displays Show the color of Shadow.")]
	public Vector3Parameter upperHemisphereLuxColor; //Field offset: 0x60
	[Tooltip("Sets the absolute intensity (in Lux) of the current HDR texture set in HDRI Sky. Functions as a Lux intensity multiplier for the sky.")]
	public FloatParameter desiredLuxValue; //Field offset: 0x68
	[Tooltip("Specifies when HDRP updates the environment lighting. When set to OnDemand, use HDRenderPipeline.RequestSkyEnvironmentUpdate() to request an update.")]
	public EnvUpdateParameter updateMode; //Field offset: 0x70
	[Tooltip("Sets the period, in seconds, at which HDRP updates the environment ligting (0 means HDRP updates it every frame).")]
	public MinFloatParameter updatePeriod; //Field offset: 0x78
	[Tooltip("When enabled, HDRP uses the Sun Disk in baked lighting.")]
	public BoolParameter includeSunInBaking; //Field offset: 0x80

	private static SkySettings() { }

	protected SkySettings() { }

	internal override Vector3 EvaluateAtmosphericAttenuation(Vector3 sunDirection, Vector3 cameraPosition) { }

	public override int GetHashCode(Camera camera) { }

	public virtual int GetHashCode() { }

	public float GetIntensityFromSettings() { }

	public abstract Type GetSkyRendererType() { }

	public static int GetUniqueID() { }

	public static int GetUniqueID(Type type) { }

	public override bool SignificantlyDivergesFrom(SkySettings otherSettings) { }

}

