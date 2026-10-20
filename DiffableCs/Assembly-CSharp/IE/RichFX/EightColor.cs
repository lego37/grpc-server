namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Color Effects/Eight Color")]
public sealed class EightColor : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	private static class IDs
	{
		internal static readonly int Dithering; //Field offset: 0x0
		internal static readonly int Downsampling; //Field offset: 0x4
		internal static readonly int InputTexture; //Field offset: 0x8
		internal static readonly int Opacity; //Field offset: 0xC
		internal static readonly int Palette; //Field offset: 0x10

		private static IDs() { }

	}

	private static Vector4[] _palette; //Field offset: 0x0
	public ColorParameter color1; //Field offset: 0x48
	public ColorParameter color2; //Field offset: 0x50
	public ColorParameter color3; //Field offset: 0x58
	public ColorParameter color4; //Field offset: 0x60
	public ColorParameter color5; //Field offset: 0x68
	public ColorParameter color6; //Field offset: 0x70
	public ColorParameter color7; //Field offset: 0x78
	public ColorParameter color8; //Field offset: 0x80
	public ClampedFloatParameter dithering; //Field offset: 0x88
	public ClampedIntParameter downsampling; //Field offset: 0x90
	public ClampedFloatParameter opacity; //Field offset: 0x98
	private Material _material; //Field offset: 0xA0

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	private static EightColor() { }

	public EightColor() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle srcRT, RTHandle destRT) { }

	public virtual void Setup() { }

}

