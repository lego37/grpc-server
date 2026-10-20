namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/White Balance", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class WhiteBalance : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Controls the color temperature HDRP uses for white balancing.")]
	public ClampedFloatParameter temperature; //Field offset: 0x38
	[Tooltip("Controls the white balance color to compensate for a green or magenta tint.")]
	public ClampedFloatParameter tint; //Field offset: 0x40

	public WhiteBalance() { }

	public override bool IsActive() { }

}

