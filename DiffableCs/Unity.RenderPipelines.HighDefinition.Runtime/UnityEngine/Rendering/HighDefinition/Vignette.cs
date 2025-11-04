namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Vignette", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class Vignette : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Specifies the mode HDRP uses to display the vignette effect.")]
	public VignetteModeParameter mode; //Field offset: 0x38
	[Tooltip("Specifies the color of the vignette.")]
	public ColorParameter color; //Field offset: 0x40
	[Tooltip("Sets the center point for the vignette.")]
	public Vector2Parameter center; //Field offset: 0x48
	[Tooltip("Controls the strength of the vignette effect.")]
	public ClampedFloatParameter intensity; //Field offset: 0x50
	[Tooltip("Controls the smoothness of the vignette borders.")]
	public ClampedFloatParameter smoothness; //Field offset: 0x58
	[Tooltip("Controls how round the vignette is, lower values result in a more square vignette.")]
	public ClampedFloatParameter roundness; //Field offset: 0x60
	[Tooltip("When enabled, the vignette is perfectly round. When disabled, the vignette matches shape with the current aspect ratio.")]
	public BoolParameter rounded; //Field offset: 0x68
	[Tooltip("Specifies a black and white mask Texture to use as a vignette.")]
	public Texture2DParameter mask; //Field offset: 0x70
	[Range(0, 1)]
	[Tooltip("Controls the opacity of the mask vignette. Lower values result in a more transparent vignette.")]
	public ClampedFloatParameter opacity; //Field offset: 0x78

	public Vignette() { }

	public override bool IsActive() { }

}

