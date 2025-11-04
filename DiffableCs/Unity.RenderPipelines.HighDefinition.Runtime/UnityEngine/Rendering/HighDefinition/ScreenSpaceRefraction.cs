namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Lighting/Screen Space Refraction", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class ScreenSpaceRefraction : VolumeComponent
{
	public enum RefractionModel
	{
		None = 0,
		Planar = 1,
		Sphere = 2,
		Thin = 3,
	}

	[Tooltip("Controls the distance at which HDRP fades out SSR near the edge of the screen.")]
	public ClampedFloatParameter screenFadeDistance; //Field offset: 0x38

	public ScreenSpaceRefraction() { }

}

