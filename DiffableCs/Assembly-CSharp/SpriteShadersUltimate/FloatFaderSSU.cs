namespace SpriteShadersUltimate;

public class FloatFaderSSU : BaseFaderSSU
{
	[Header("Range:")]
	public float fromValue; //Field offset: 0x20
	public float toValue; //Field offset: 0x24

	public FloatFaderSSU(string newName, float newFrom, float newTo) { }

}

