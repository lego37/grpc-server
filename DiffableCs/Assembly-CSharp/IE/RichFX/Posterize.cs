namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Artistic/Posterize")]
public sealed class Posterize : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public FloatParameter _Gamma; //Field offset: 0x48
	public ClampedIntParameter _ColorCount; //Field offset: 0x50
	private Material m_Material; //Field offset: 0x58

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Posterize() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

