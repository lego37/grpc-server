namespace MagicaCloth2;

public struct WindParams : IValid
{
	public float influence; //Field offset: 0x0
	public float frequency; //Field offset: 0x4
	public float turbulence; //Field offset: 0x8
	public float blend; //Field offset: 0xC
	public float synchronization; //Field offset: 0x10
	public float depthWeight; //Field offset: 0x14
	public float movingWind; //Field offset: 0x18

	public void Convert(WindSettings sdata) { }

	public override bool IsValid() { }

}

