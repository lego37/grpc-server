namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Screen Distortions/Screen Glitch")]
public sealed class ScreenGlitch : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter intensity; //Field offset: 0x48
	public FloatParameter speed; //Field offset: 0x50
	public ClampedFloatParameter xDisplacement; //Field offset: 0x58
	public FloatParameter randomInferencePower; //Field offset: 0x60
	public FloatParameter linePower; //Field offset: 0x68
	public ClampedFloatParameter colorLerp; //Field offset: 0x70
	private Material m_Material; //Field offset: 0x78

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public ScreenGlitch() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

