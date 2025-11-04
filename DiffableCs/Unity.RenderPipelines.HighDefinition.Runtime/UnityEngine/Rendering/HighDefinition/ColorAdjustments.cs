namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Color Adjustments", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class ColorAdjustments : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Adjusts the brightness of the image just before color grading, in EV.")]
	public FloatParameter postExposure; //Field offset: 0x38
	[Tooltip("Controls the overall range of the tonal values.")]
	public ClampedFloatParameter contrast; //Field offset: 0x40
	[Tooltip("Specifies the color that HDRP tints the render to.")]
	public ColorParameter colorFilter; //Field offset: 0x48
	[Tooltip("Controls the hue of all colors in the render.")]
	public ClampedFloatParameter hueShift; //Field offset: 0x50
	[Tooltip("Controls the intensity of all colors in the render.")]
	public ClampedFloatParameter saturation; //Field offset: 0x58

	public ColorAdjustments() { }

	public override bool IsActive() { }

}

