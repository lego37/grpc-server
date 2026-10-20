namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Film Grain", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class FilmGrain : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Specifies the type of grain to use. Select a preset or select \"Custom\" to provide your own Texture.")]
	public FilmGrainLookupParameter type; //Field offset: 0x38
	[Tooltip("Use the slider to set the strength of the Film Grain effect.")]
	public ClampedFloatParameter intensity; //Field offset: 0x40
	[Tooltip("Controls the noisiness response curve. The higher you set this value, the less noise there is in brighter areas.")]
	public ClampedFloatParameter response; //Field offset: 0x48
	[Tooltip("Specifies a tileable Texture to use for the grain. The neutral value for this Texture is 0.5 which means that HDRP does not apply grain at this value.")]
	public Texture2DParameter texture; //Field offset: 0x50

	public FilmGrain() { }

	public override bool IsActive() { }

}

