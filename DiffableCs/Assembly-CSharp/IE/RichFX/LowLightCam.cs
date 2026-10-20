namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Others/Low Light Cam")]
public sealed class LowLightCam : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public BoolParameter enabled; //Field offset: 0x48
	public ClampedFloatParameter vignetteIntensity; //Field offset: 0x50
	public ClampedFloatParameter noiseIntensity; //Field offset: 0x58
	public ClampedFloatParameter contrast; //Field offset: 0x60
	public ClampedFloatParameter brightness; //Field offset: 0x68
	private Material m_Material; //Field offset: 0x70

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public LowLightCam() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

