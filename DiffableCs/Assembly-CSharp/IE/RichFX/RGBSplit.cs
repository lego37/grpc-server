namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Screen Distortions/RGB Split")]
public sealed class RGBSplit : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter intensity; //Field offset: 0x48
	public FloatParameter angle; //Field offset: 0x50
	private Material m_Material; //Field offset: 0x58

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public RGBSplit() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

