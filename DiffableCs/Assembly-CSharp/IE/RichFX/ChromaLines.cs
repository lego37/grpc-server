namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Screen Distortions/Chroma Lines")]
public sealed class ChromaLines : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter intensity; //Field offset: 0x48
	public ClampedFloatParameter scanlinesIntensity; //Field offset: 0x50
	public FloatParameter speed; //Field offset: 0x58
	public IntParameter scanlinesCount; //Field offset: 0x60
	private Material m_Material; //Field offset: 0x68

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public ChromaLines() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

