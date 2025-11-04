namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Artistic/Rainbow Flow")]
public sealed class RainbowFlow : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public IntParameter steps; //Field offset: 0x48
	public ClampedFloatParameter speed; //Field offset: 0x50
	public FloatParameter multiplier; //Field offset: 0x58
	public BoolParameter blackAndWhite; //Field offset: 0x60
	private Material m_Material; //Field offset: 0x68

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public RainbowFlow() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

