namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Split Toning", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class SplitToning : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Specifies the color to use for shadows.")]
	public ColorParameter shadows; //Field offset: 0x38
	[Tooltip("Specifies the color to use for highlights.")]
	public ColorParameter highlights; //Field offset: 0x40
	[Tooltip("Controls the balance between the colors in the highlights and shadows.")]
	public ClampedFloatParameter balance; //Field offset: 0x48

	public SplitToning() { }

	public override bool IsActive() { }

}

