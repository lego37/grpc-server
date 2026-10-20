namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Edge Effects/Simple Outline")]
public sealed class SimpleOutline : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter intensity; //Field offset: 0x48
	public ClampedFloatParameter threshold; //Field offset: 0x50
	private Material m_Material; //Field offset: 0x58

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public SimpleOutline() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

