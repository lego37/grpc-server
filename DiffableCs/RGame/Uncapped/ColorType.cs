namespace Uncapped;

public class ColorType : IntegerElement<ColorType, ColorTable>
{
	public string Name; //Field offset: 0x18
	public Color Color; //Field offset: 0x20

	public ColorType() { }

	public virtual string GetName() { }

}

