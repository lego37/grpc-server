namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Others/Zoom")]
public sealed class Zoom : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter scale; //Field offset: 0x48
	public ClampedFloatParameter centerX; //Field offset: 0x50
	public ClampedFloatParameter centerY; //Field offset: 0x58
	private Material m_Material; //Field offset: 0x60

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Zoom() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

