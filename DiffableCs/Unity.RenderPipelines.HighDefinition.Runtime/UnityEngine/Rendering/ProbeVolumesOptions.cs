namespace UnityEngine.Rendering;

[VolumeComponentMenuForRenderPipeline("Lighting/Probe Volumes Options (Experimental)", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class ProbeVolumesOptions : VolumeComponent
{
	[Tooltip("The overridden normal bias to be applied to the world position when sampling the Probe Volumes data structure. Unit is meters.")]
	public ClampedFloatParameter normalBias; //Field offset: 0x38
	[Tooltip("A bias alongside the view vector to be applied to the world position when sampling the Probe Volumes data structure. Unit is meters.")]
	public ClampedFloatParameter viewBias; //Field offset: 0x40
	[Tooltip("Whether to scale the bias for Probe Volumes by the minimum distance between probes.")]
	public BoolParameter scaleBiasWithMinProbeDistance; //Field offset: 0x48
	[AdditionalProperty]
	[Tooltip("Noise to be applied to the sampling position. It can hide seams issues between subdivision levels, but introduces noise.")]
	public ClampedFloatParameter samplingNoise; //Field offset: 0x50
	[AdditionalProperty]
	[Tooltip("Whether to animate the noise when TAA is enabled. It can potentially remove the visible noise patterns.")]
	public BoolParameter animateSamplingNoise; //Field offset: 0x58
	[AdditionalProperty]
	[Tooltip("Method used to reduce leaks. Currently available modes are crude, but cheap methods.")]
	public APVLeakReductionModeParameter leakReductionMode; //Field offset: 0x60
	[AdditionalProperty]
	[Tooltip("Controls how normal based leak reduction is applied. Lower values would consider all probes equally important, while higher ones would favor probes further along the normal direction of the surface.")]
	public ClampedFloatParameter minValidDotProductValue; //Field offset: 0x68
	[AdditionalProperty]
	[Tooltip("When enabled, reflection probe normalization can only decrease the reflection intensity.")]
	public BoolParameter occlusionOnlyReflectionNormalization; //Field offset: 0x70

	public ProbeVolumesOptions() { }

}

