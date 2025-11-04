namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Lens Distortion", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class LensDistortion : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Controls the overall strength of the distortion effect.")]
	public ClampedFloatParameter intensity; //Field offset: 0x38
	[Tooltip("Controls the distortion intensity on the x-axis. Acts as a multiplier.")]
	public ClampedFloatParameter xMultiplier; //Field offset: 0x40
	[Tooltip("Controls the distortion intensity on the x-axis. Acts as a multiplier.")]
	public ClampedFloatParameter yMultiplier; //Field offset: 0x48
	[Tooltip("Distortion center point. 0.5,0.5 is center of the screen.")]
	public Vector2Parameter center; //Field offset: 0x50
	[Tooltip("Controls global screen scaling for the distortion effect. Use this to hide the screen borders when using a high \"Intensity\".")]
	public ClampedFloatParameter scale; //Field offset: 0x58

	public LensDistortion() { }

	public override bool IsActive() { }

}

