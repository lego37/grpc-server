namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Edge Effects/Edge Detection")]
public sealed class EdgeDetection : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter threshold; //Field offset: 0x48
	private Material m_Material; //Field offset: 0x50

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public EdgeDetection() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

