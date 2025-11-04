namespace UnityEngine.Rendering.HighDefinition;

[SkyUniqueID(3)]
[VolumeComponentMenuForRenderPipeline("Sky/Gradient Sky", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class GradientSky : SkySettings
{
	[Tooltip("Specifies the color of the upper hemisphere of the sky.")]
	public ColorParameter top; //Field offset: 0x88
	[Tooltip("Specifies the color at the horizon.")]
	public ColorParameter middle; //Field offset: 0x90
	[Tooltip("Specifies the color of the lower hemisphere of the sky. This is below the horizon.")]
	public ColorParameter bottom; //Field offset: 0x98
	[Tooltip("Sets the size of the horizon (Middle color).")]
	public MinFloatParameter gradientDiffusion; //Field offset: 0xA0

	public GradientSky() { }

	public virtual int GetHashCode() { }

	public virtual Type GetSkyRendererType() { }

}

