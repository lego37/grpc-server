namespace SpriteShadersUltimate;

public class ColorFaderSSU : BaseFaderSSU
{
	[ColorUsage(True, True)]
	[Header("Range:")]
	public Color fromValue; //Field offset: 0x20
	[ColorUsage(True, True)]
	public Color toValue; //Field offset: 0x30

	public ColorFaderSSU(string newName, Color newFrom, Color newTo) { }

}

