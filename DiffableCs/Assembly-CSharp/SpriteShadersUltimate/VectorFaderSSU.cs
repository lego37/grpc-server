namespace SpriteShadersUltimate;

public class VectorFaderSSU : BaseFaderSSU
{
	[Header("Range:")]
	public Vector4 fromValue; //Field offset: 0x20
	public Vector4 toValue; //Field offset: 0x30

	public VectorFaderSSU(string newName, Vector4 newFrom, Vector4 newTo) { }

}

