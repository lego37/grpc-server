namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Others/Bloom Streak")]
public sealed class BloomStreak : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	private static class ShaderIDs
	{
		internal static readonly int Color; //Field offset: 0x0
		internal static readonly int HighTexture; //Field offset: 0x4
		internal static readonly int InputTexture; //Field offset: 0x8
		internal static readonly int Intensity; //Field offset: 0xC
		internal static readonly int SourceTexture; //Field offset: 0x10
		internal static readonly int Stretch; //Field offset: 0x14
		internal static readonly int Threshold; //Field offset: 0x18

		private static ShaderIDs() { }

	}

	public ClampedFloatParameter threshold; //Field offset: 0x48
	public ClampedFloatParameter stretch; //Field offset: 0x50
	public ClampedFloatParameter intensity; //Field offset: 0x58
	public ColorParameter tint; //Field offset: 0x60
	public ClampedFloatParameter hueShift; //Field offset: 0x68
	private Material _material; //Field offset: 0x70
	private MaterialPropertyBlock _prop; //Field offset: 0x78
	private Dictionary<Int32, StreakPyramid> _pyramids; //Field offset: 0x80

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public BloomStreak() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	private StreakPyramid GetPyramid(HDCamera camera) { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle srcRT, RTHandle destRT) { }

	public virtual void Setup() { }

}

