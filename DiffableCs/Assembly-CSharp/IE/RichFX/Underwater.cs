namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Screen Distortions/Underwater")]
public sealed class Underwater : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter amount; //Field offset: 0x48
	public FloatParameter speed; //Field offset: 0x50
	private Material m_Material; //Field offset: 0x58

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Underwater() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

