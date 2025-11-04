namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Screen Distortions/Wobble")]
public sealed class Wobble : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter amplitude; //Field offset: 0x48
	public FloatParameter speed; //Field offset: 0x50
	public FloatParameter frequence; //Field offset: 0x58
	private Material m_Material; //Field offset: 0x60

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Wobble() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

