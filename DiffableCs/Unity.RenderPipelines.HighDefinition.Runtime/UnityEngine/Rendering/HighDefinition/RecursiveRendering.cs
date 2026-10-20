namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Ray Tracing/Recursive Rendering (Preview)", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class RecursiveRendering : VolumeComponent
{
	[Tooltip("Enable. Enables recursive rendering.")]
	public BoolParameter enable; //Field offset: 0x38
	[Tooltip("Layer Mask. Layer mask used to include the objects for recursive rendering.")]
	public LayerMaskParameter layerMask; //Field offset: 0x40
	[Tooltip("Max Depth. Defines the maximal recursion for rays.")]
	public ClampedIntParameter maxDepth; //Field offset: 0x48
	public MinFloatParameter rayLength; //Field offset: 0x50
	[Tooltip("Minmal Smoothness for Reflection. If the surface has a smoothness value below this threshold, a reflection ray will not be case and it will fallback on other techniques.")]
	public ClampedFloatParameter minSmoothness; //Field offset: 0x58
	[AdditionalProperty]
	[Tooltip("Controls which sources are used to fallback on when the traced ray misses.")]
	public RayTracingFallbackHierachyParameter rayMiss; //Field offset: 0x60
	[AdditionalProperty]
	[Tooltip("Controls the fallback hierarchy for lighting the last bounce.")]
	public RayTracingFallbackHierachyParameter lastBounce; //Field offset: 0x68
	[AdditionalProperty]
	[Tooltip("Controls the dimmer applied to the ambient and legacy light probes.")]
	public ClampedFloatParameter ambientProbeDimmer; //Field offset: 0x70

	public RecursiveRendering() { }

}

