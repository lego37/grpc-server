namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Panini Projection", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class PaniniProjection : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Controls the panini projection distance. This controls the strength of the distorion.")]
	public ClampedFloatParameter distance; //Field offset: 0x38
	[Indent(1)]
	[Tooltip("Controls how much cropping HDRP applies to the screen with the panini projection effect. A value of 1 crops the distortion to the edge of the screen.")]
	public ClampedFloatParameter cropToFit; //Field offset: 0x40

	public PaniniProjection() { }

	public override bool IsActive() { }

}

