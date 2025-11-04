namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Artistic/Pencil Sketch")]
public sealed class PencilSketch : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public IntParameter steps; //Field offset: 0x48
	public ClampedFloatParameter tolerance; //Field offset: 0x50
	private Material m_Material; //Field offset: 0x58

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public PencilSketch() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

