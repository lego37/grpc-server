namespace MagicaCloth2;

public class WindSettings : IValid, IDataValidate
{
	[Range(0, 2)]
	public float influence; //Field offset: 0x10
	[Range(0, 2)]
	public float frequency; //Field offset: 0x14
	[Range(0, 2)]
	public float turbulence; //Field offset: 0x18
	[Range(0, 1)]
	public float blend; //Field offset: 0x1C
	[Range(0, 1)]
	public float synchronization; //Field offset: 0x20
	[Range(0, 1)]
	public float depthWeight; //Field offset: 0x24
	[Range(0, 10)]
	public float movingWind; //Field offset: 0x28

	public WindSettings() { }

	public WindSettings Clone() { }

	public override void DataValidate() { }

	public override bool IsValid() { }

}

