namespace Uncapped;

public class TracerData
{
	public int BurstCount; //Field offset: 0x10
	public float InitialDelay; //Field offset: 0x14
	public float Delay; //Field offset: 0x18
	public float OvershootDistance; //Field offset: 0x1C
	public float Speed; //Field offset: 0x20
	public float AccuracyDeg; //Field offset: 0x24
	[Range(0, 1)]
	public float GroundBias; //Field offset: 0x28
	public TracerTarget TracerHits; //Field offset: 0x2C
	public HitDelay HitDelay; //Field offset: 0x30

	public TracerData() { }

}

