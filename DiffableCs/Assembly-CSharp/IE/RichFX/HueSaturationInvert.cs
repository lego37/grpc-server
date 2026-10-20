namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Color Effects/Hue Saturation Invert")]
public sealed class HueSaturationInvert : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter hueShift; //Field offset: 0x48
	public ClampedFloatParameter saturation; //Field offset: 0x50
	public ClampedFloatParameter invert; //Field offset: 0x58
	private Material m_Material; //Field offset: 0x60

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public HueSaturationInvert() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

