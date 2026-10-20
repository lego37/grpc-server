namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Others/Nightvision")]
public sealed class Nightvision : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public BoolParameter enabled; //Field offset: 0x48
	public ClampedFloatParameter darkness; //Field offset: 0x50
	public ClampedFloatParameter greenPower; //Field offset: 0x58
	private Material m_Material; //Field offset: 0x60

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Nightvision() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

