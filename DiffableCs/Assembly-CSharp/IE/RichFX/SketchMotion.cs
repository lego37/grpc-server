namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Artistic/Sketch Motion")]
public sealed class SketchMotion : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter sketchiness; //Field offset: 0x48
	public ClampedFloatParameter speed; //Field offset: 0x50
	public ClampedFloatParameter motionAmount; //Field offset: 0x58
	public ClampedFloatParameter baseModifier; //Field offset: 0x60
	public BoolParameter invert; //Field offset: 0x68
	public BoolParameter colored; //Field offset: 0x70
	private Material m_Material; //Field offset: 0x78

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public SketchMotion() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

