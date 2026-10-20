namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Screen Distortions/Displace View")]
public sealed class DisplaceView : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public Vector2Parameter amount; //Field offset: 0x48
	private Material m_Material; //Field offset: 0x50

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public DisplaceView() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

