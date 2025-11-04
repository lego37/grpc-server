namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Screen Distortions/Slice")]
public sealed class Slice : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	private static class ShaderIDs
	{
		internal static readonly int Direction; //Field offset: 0x0
		internal static readonly int Displacement; //Field offset: 0x4
		internal static readonly int InputTexture; //Field offset: 0x8
		internal static readonly int Rows; //Field offset: 0xC
		internal static readonly int Seed; //Field offset: 0x10

		private static ShaderIDs() { }

	}

	public FloatParameter rowCount; //Field offset: 0x48
	public ClampedFloatParameter angle; //Field offset: 0x50
	public ClampedFloatParameter displacement; //Field offset: 0x58
	public IntParameter randomSeed; //Field offset: 0x60
	private Material _material; //Field offset: 0x68

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Slice() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle srcRT, RTHandle destRT) { }

	public virtual void Setup() { }

}

