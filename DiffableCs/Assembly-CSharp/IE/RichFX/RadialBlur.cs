namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Blurs/Radial Blur")]
public sealed class RadialBlur : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter intensity; //Field offset: 0x48
	public ClampedFloatParameter centerX; //Field offset: 0x50
	public ClampedFloatParameter centerY; //Field offset: 0x58
	public ClampedFloatParameter radius; //Field offset: 0x60
	public ClampedIntParameter samples; //Field offset: 0x68
	private Material m_Material; //Field offset: 0x70

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public RadialBlur() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

