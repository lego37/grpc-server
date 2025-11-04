namespace SpriteShadersUltimate;

public class BaseFaderSSU
{
	[Header("Property Name:")]
	public string propertyName; //Field offset: 0x10
	[Header("Time:")]
	[Range(0, 1)]
	public float fromTime; //Field offset: 0x18
	[Range(0, 1)]
	public float toTime; //Field offset: 0x1C

	public BaseFaderSSU() { }

}

