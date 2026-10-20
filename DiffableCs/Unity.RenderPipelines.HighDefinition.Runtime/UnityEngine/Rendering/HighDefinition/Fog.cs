namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Fog", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class Fog : VolumeComponentWithQuality
{
	internal const float minFogScreenResolutionPercentage = 6,25; //Field offset: 0x0
	internal const float maxFogScreenResolutionPercentage = 50; //Field offset: 0x0
	internal const int maxFogSliceCount = 512; //Field offset: 0x0
	internal const float optimalFogScreenResolutionPercentage = 12,5; //Field offset: 0x0
	[Tooltip("Enables the fog.")]
	public BoolParameter enabled; //Field offset: 0x40
	public FogColorParameter colorMode; //Field offset: 0x48
	[Tooltip("Specifies the constant color of the fog.")]
	public ColorParameter color; //Field offset: 0x50
	[Tooltip("Specifies the tint of the fog.")]
	public ColorParameter tint; //Field offset: 0x58
	[Tooltip("Sets the maximum fog distance HDRP uses when it shades the skybox or the Far Clipping Plane of the Camera.")]
	public MinFloatParameter maxFogDistance; //Field offset: 0x60
	[AdditionalProperty]
	[Tooltip("Controls the maximum mip map HDRP uses for mip fog (0 is the lowest mip and 1 is the highest mip).")]
	public ClampedFloatParameter mipFogMaxMip; //Field offset: 0x68
	[AdditionalProperty]
	[Tooltip("Sets the distance at which HDRP uses the minimum mip image of the blurred sky texture as the fog color.")]
	public MinFloatParameter mipFogNear; //Field offset: 0x70
	[AdditionalProperty]
	[Tooltip("Sets the distance at which HDRP uses the maximum mip image of the blurred sky texture as the fog color.")]
	public MinFloatParameter mipFogFar; //Field offset: 0x78
	public FloatParameter baseHeight; //Field offset: 0x80
	public FloatParameter maximumHeight; //Field offset: 0x88
	[DisplayInfo(name = "Fog Attenuation Distance")]
	public MinFloatParameter meanFreePath; //Field offset: 0x90
	[DisplayInfo(name = "Volumetric Fog")]
	public BoolParameter enableVolumetricFog; //Field offset: 0x98
	public ColorParameter albedo; //Field offset: 0xA0
	[DisplayInfo(name = "GI Dimmer")]
	public ClampedFloatParameter globalLightProbeDimmer; //Field offset: 0xA8
	public MinFloatParameter depthExtent; //Field offset: 0xB0
	[Tooltip("Specifies the denoising technique to use for the volumetric effect.")]
	public FogDenoisingModeParameter denoisingMode; //Field offset: 0xB8
	[AdditionalProperty]
	public ClampedFloatParameter anisotropy; //Field offset: 0xC0
	[AdditionalProperty]
	[Tooltip("Controls the distribution of slices along the Camera's focal axis. 0 is exponential distribution and 1 is linear distribution.")]
	public ClampedFloatParameter sliceDistributionUniformity; //Field offset: 0xC8
	[AdditionalProperty]
	[FormerlySerializedAs("fogControlMode")]
	[SerializeField]
	[Tooltip("Specifies which method to use to control the performance and quality of the volumetric fog.")]
	private FogControlParameter m_FogControlMode; //Field offset: 0xD0
	[AdditionalProperty]
	[Tooltip("Controls the resolution of the volumetric buffer (3D texture) along the x-axis and y-axis relative to the resolution of the screen.")]
	public ClampedFloatParameter screenResolutionPercentage; //Field offset: 0xD8
	[AdditionalProperty]
	[Tooltip("Controls the number of slices to use the volumetric buffer (3D texture) along the camera's focal axis.")]
	public ClampedIntParameter volumeSliceCount; //Field offset: 0xE0
	[AdditionalProperty]
	[FormerlySerializedAs("volumetricFogBudget")]
	[SerializeField]
	[Tooltip("Controls the performance to quality ratio of the volumetric fog. A value of 0 being the least resource-intensive and a value of 1 being the highest quality.")]
	private ClampedFloatParameter m_VolumetricFogBudget; //Field offset: 0xE8
	[AdditionalProperty]
	[FormerlySerializedAs("resolutionDepthRatio")]
	[SerializeField]
	[Tooltip("Controls how Unity shares resources between Screen (x-axis and y-axis) and Depth (z-axis) resolutions.")]
	public ClampedFloatParameter m_ResolutionDepthRatio; //Field offset: 0xF0
	[AdditionalProperty]
	[Tooltip("When enabled, HDRP only includes directional Lights when it evaluates volumetric fog.")]
	public BoolParameter directionalLightsOnly; //Field offset: 0xF8

	public FogControl fogControlMode
	{
		 get { } //Length: 151
		 set { } //Length: 42
	}

	public float resolutionDepthRatio
	{
		 get { } //Length: 153
		 set { } //Length: 42
	}

	public float volumetricFogBudget
	{
		 get { } //Length: 153
		 set { } //Length: 42
	}

	public Fog() { }

	public FogControl get_fogControlMode() { }

	public float get_resolutionDepthRatio() { }

	public float get_volumetricFogBudget() { }

	internal static bool IsFogEnabled(HDCamera hdCamera) { }

	internal static bool IsPBRFogEnabled(HDCamera hdCamera) { }

	internal static bool IsVolumetricFogEnabled(HDCamera hdCamera) { }

	private static float ScaleHeightFromLayerDepth(float d) { }

	public void set_fogControlMode(FogControl value) { }

	public void set_resolutionDepthRatio(float value) { }

	public void set_volumetricFogBudget(float value) { }

	internal static void UpdateShaderVariablesGlobalCB(ref ShaderVariablesGlobal cb, HDCamera hdCamera) { }

	private void UpdateShaderVariablesGlobalCBFogParameters(ref ShaderVariablesGlobal cb, HDCamera hdCamera) { }

	private static void UpdateShaderVariablesGlobalCBNeutralParameters(ref ShaderVariablesGlobal cb) { }

}

