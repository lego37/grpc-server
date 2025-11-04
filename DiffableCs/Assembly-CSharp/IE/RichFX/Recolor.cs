namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Color Effects/Recolor")]
public sealed class Recolor : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	internal enum DitherType
	{
		Bayer2x2 = 0,
		Bayer3x3 = 1,
		Bayer4x4 = 2,
		Bayer8x8 = 3,
	}

	internal sealed class DitherTypeParameter : VolumeParameter<DitherType>
	{

		public DitherTypeParameter() { }

	}

	internal enum EdgeSource
	{
		Color = 0,
		Depth = 1,
		Normal = 2,
	}

	internal sealed class EdgeSourceParameter : VolumeParameter<EdgeSource>
	{

		public EdgeSourceParameter() { }

	}

	private static class ShaderIDs
	{
		internal static readonly int DitherStrength; //Field offset: 0x0
		internal static readonly int DitherTexture; //Field offset: 0x4
		internal static readonly int EdgeColor; //Field offset: 0x8
		internal static readonly int EdgeThresholds; //Field offset: 0xC
		internal static readonly int FillOpacity; //Field offset: 0x10
		internal static readonly int InputTexture; //Field offset: 0x14

		private static ShaderIDs() { }

	}

	public ColorParameter edgeColor; //Field offset: 0x48
	public EdgeSourceParameter edgeSource; //Field offset: 0x50
	public ClampedFloatParameter edgeThreshold; //Field offset: 0x58
	public ClampedFloatParameter edgeContrast; //Field offset: 0x60
	public GradientParameter fillGradient; //Field offset: 0x68
	public ClampedFloatParameter fillOpacity; //Field offset: 0x70
	public DitherTypeParameter ditherType; //Field offset: 0x78
	public ClampedFloatParameter ditherStrength; //Field offset: 0x80
	private Material _material; //Field offset: 0x88
	private Gradient _cachedGradient; //Field offset: 0x90
	private GradientColorKey[] _cachedColorKeys; //Field offset: 0x98
	private DitherType _ditherType; //Field offset: 0xA0
	private Texture2D _ditherTexture; //Field offset: 0xA8

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Recolor() { }

	public virtual void Cleanup() { }

	private static Texture2D GenerateDitherTexture(DitherType type) { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle srcRT, RTHandle destRT) { }

	public virtual void Setup() { }

}

