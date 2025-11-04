namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Screen Distortions/Glitch")]
public sealed class Glitch : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	private static class ShaderIDs
	{
		internal static readonly int BlockSeed1; //Field offset: 0x0
		internal static readonly int BlockSeed2; //Field offset: 0x4
		internal static readonly int BlockStrength; //Field offset: 0x8
		internal static readonly int BlockStride; //Field offset: 0xC
		internal static readonly int Drift; //Field offset: 0x10
		internal static readonly int InputTexture; //Field offset: 0x14
		internal static readonly int Jitter; //Field offset: 0x18
		internal static readonly int Jump; //Field offset: 0x1C
		internal static readonly int Seed; //Field offset: 0x20
		internal static readonly int Shake; //Field offset: 0x24

		private static ShaderIDs() { }

	}

	public ClampedFloatParameter block; //Field offset: 0x48
	public ClampedFloatParameter drift; //Field offset: 0x50
	public ClampedFloatParameter jitter; //Field offset: 0x58
	public ClampedFloatParameter jump; //Field offset: 0x60
	public ClampedFloatParameter shake; //Field offset: 0x68
	private Material _material; //Field offset: 0x70
	private float _prevTime; //Field offset: 0x78
	private float _jumpTime; //Field offset: 0x7C
	private float _blockTime; //Field offset: 0x80
	private int _blockSeed1; //Field offset: 0x84
	private int _blockSeed2; //Field offset: 0x88
	private int _blockStride; //Field offset: 0x8C

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Glitch() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle srcRT, RTHandle destRT) { }

	public virtual void Setup() { }

}

