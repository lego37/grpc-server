namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Color Effects/CGA Filter")]
public sealed class CGAFilter : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	internal enum ColorPalette
	{
		Palette1 = 0,
		Palette2 = 1,
		Palette3 = 2,
		Palette4 = 3,
		Palette5 = 4,
		Palette6 = 5,
		Palette7 = 6,
		Palette8 = 7,
	}

	internal sealed class ColorPaletteTypeParam : VolumeParameter<ColorPalette>
	{

		public ColorPaletteTypeParam() { }

	}

	public BoolParameter enabled; //Field offset: 0x48
	public ClampedFloatParameter gamma; //Field offset: 0x50
	public ColorPaletteTypeParam colorPalette; //Field offset: 0x58
	private Material m_Material; //Field offset: 0x60

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public CGAFilter() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

