namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Bloom", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class Bloom : VolumeComponentWithQuality, IPostProcessComponent
{
	[Header("Bloom")]
	[Tooltip("Set the level of brightness to filter out pixels under this level. This value is expressed in gamma-space. A value above 0 will disregard energy conservation rules.")]
	public MinFloatParameter threshold; //Field offset: 0x40
	[Tooltip("Controls the strength of the bloom filter.")]
	public ClampedFloatParameter intensity; //Field offset: 0x48
	[Tooltip("Set the radius of the bloom effect")]
	public ClampedFloatParameter scatter; //Field offset: 0x50
	[Tooltip("Use the color picker to select a color for the Bloom effect to tint to.")]
	public ColorParameter tint; //Field offset: 0x58
	[Header("Lens Dirt")]
	[Tooltip("Specifies a Texture to add smudges or dust to the bloom effect.")]
	public Texture2DParameter dirtTexture; //Field offset: 0x60
	[Tooltip("Controls the strength of the lens dirt.")]
	public MinFloatParameter dirtIntensity; //Field offset: 0x68
	[AdditionalProperty]
	[Tooltip("When enabled, bloom stretches horizontally depending on the current physical Camera's Anamorphism property value.")]
	public BoolParameter anamorphic; //Field offset: 0x70
	[AdditionalProperty]
	[FormerlySerializedAs("resolution")]
	[Header("Advanced Tweaks")]
	[SerializeField]
	[Tooltip("Specifies the resolution at which HDRP processes the effect. Quarter resolution is less resource intensive but can result in aliasing artifacts.")]
	private BloomResolutionParameter m_Resolution; //Field offset: 0x78
	[AdditionalProperty]
	[SerializeField]
	[Tooltip("When enabled, bloom uses multiple bilinear samples for the prefiltering pass.")]
	private BoolParameter m_HighQualityPrefiltering; //Field offset: 0x80
	[AdditionalProperty]
	[FormerlySerializedAs("highQualityFiltering")]
	[SerializeField]
	[Tooltip("When enabled, bloom uses bicubic sampling instead of bilinear sampling for the upsampling passes.")]
	private BoolParameter m_HighQualityFiltering; //Field offset: 0x88

	public bool highQualityFiltering
	{
		 get { } //Length: 130
		 set { } //Length: 42
	}

	public bool highQualityPrefiltering
	{
		 get { } //Length: 130
		 set { } //Length: 42
	}

	public BloomResolution resolution
	{
		 get { } //Length: 123
		 set { } //Length: 39
	}

	public Bloom() { }

	public bool get_highQualityFiltering() { }

	public bool get_highQualityPrefiltering() { }

	public BloomResolution get_resolution() { }

	public override bool IsActive() { }

	public void set_highQualityFiltering(bool value) { }

	public void set_highQualityPrefiltering(bool value) { }

	public void set_resolution(BloomResolution value) { }

}

