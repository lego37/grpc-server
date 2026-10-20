namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Screen Distortions/Texture Distortion")]
public sealed class TextureDistortion : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter intensity; //Field offset: 0x48
	public ClampedFloatParameter speed; //Field offset: 0x50
	public TextureParameter distortionTexture; //Field offset: 0x58
	private Material m_Material; //Field offset: 0x60

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public TextureDistortion() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

