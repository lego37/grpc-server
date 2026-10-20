namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Chromatic Aberration", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class ChromaticAberration : VolumeComponentWithQuality, IPostProcessComponent
{
	[Tooltip("Specifies a Texture which HDRP uses to shift the hue of chromatic aberrations.")]
	public Texture2DParameter spectralLut; //Field offset: 0x40
	[Tooltip("Use the slider to set the strength of the Chromatic Aberration effect.")]
	public ClampedFloatParameter intensity; //Field offset: 0x48
	[FormerlySerializedAs("maxSamples")]
	[SerializeField]
	[Tooltip("Controls the maximum number of samples HDRP uses to render the effect. A lower sample number results in better performance.")]
	private ClampedIntParameter m_MaxSamples; //Field offset: 0x50

	public int maxSamples
	{
		 get { } //Length: 123
		 set { } //Length: 39
	}

	public ChromaticAberration() { }

	public int get_maxSamples() { }

	public override bool IsActive() { }

	public void set_maxSamples(int value) { }

}

