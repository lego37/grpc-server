namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Color Effects/Overlay")]
public sealed class Overlay : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	internal enum BlendMode
	{
		Normal = 0,
		Screen = 1,
		Overlay = 2,
		Multiply = 3,
		SoftLight = 4,
		HardLight = 5,
	}

	internal sealed class BlendModeParameter : VolumeParameter<BlendMode>
	{

		public BlendModeParameter() { }

	}

	internal enum SourceType
	{
		Color = 0,
		Gradient = 1,
		Texture = 2,
	}

	internal sealed class SourceTypeParameter : VolumeParameter<SourceType>
	{

		public SourceTypeParameter() { }

	}

	public SourceTypeParameter sourceType; //Field offset: 0x48
	public BlendModeParameter blendMode; //Field offset: 0x50
	public ClampedFloatParameter opacity; //Field offset: 0x58
	public ColorParameter color; //Field offset: 0x60
	public GradientParameter gradient; //Field offset: 0x68
	public ClampedFloatParameter angle; //Field offset: 0x70
	public TextureParameter texture; //Field offset: 0x78
	public BoolParameter sourceAlpha; //Field offset: 0x80
	private GradientColorKey[] _gradientCache; //Field offset: 0x88
	private Material m_Material; //Field offset: 0x90

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Overlay() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

