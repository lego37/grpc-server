namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Ray Tracing/Path Tracing (Preview)", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class PathTracing : VolumeComponent
{
	[Tooltip("Enables path tracing (thus disabling most other passes).")]
	public BoolParameter enable; //Field offset: 0x38
	[Tooltip("Defines the layers that path tracing should include.")]
	public LayerMaskParameter layerMask; //Field offset: 0x40
	[Tooltip("Defines the maximum number of paths cast within each pixel, over time (one per frame).")]
	public ClampedIntParameter maximumSamples; //Field offset: 0x48
	[Tooltip("Defines the minimum number of bounces for each path, in [1, 32].")]
	public ClampedIntParameter minimumDepth; //Field offset: 0x50
	[Tooltip("Defines the maximum number of bounces for each path, in [minimumDepth, 32].")]
	public ClampedIntParameter maximumDepth; //Field offset: 0x58
	[Tooltip("Defines the maximum, post-exposed luminance computed for indirect path segments. Lower values help prevent noise and fireflies (very bright pixels), but introduce bias by darkening the overall result. Increase this value if your image looks too dark.")]
	public MinFloatParameter maximumIntensity; //Field offset: 0x60
	[Tooltip("Defines if and when sky importance sampling is enabled. It should be turned on for sky models with high contrast and bright spots, and turned off for smooth, uniform skies.")]
	public SkyImportanceSamplingParameter skyImportanceSampling; //Field offset: 0x68
	[Tooltip("Defines the number of tiles (X: width, Y: height) and the indices of the current tile (Z: i in [0, width[, W: j in [0, height[) for interleaved tiled rendering.")]
	public Vector4Parameter tilingParameters; //Field offset: 0x70
	[Tooltip("Defines the mode used to calculate the noise index used per path tracing sample.")]
	public SeedModeParameter seedMode; //Field offset: 0x78

	public PathTracing() { }

}

