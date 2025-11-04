namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Screen Distortions/Distort")]
public sealed class Distort : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public FloatParameter speed; //Field offset: 0x48
	public ClampedFloatParameter amplitude; //Field offset: 0x50
	public FloatParameter fractionX; //Field offset: 0x58
	public FloatParameter fractionY; //Field offset: 0x60
	private Material m_Material; //Field offset: 0x68

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Distort() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

