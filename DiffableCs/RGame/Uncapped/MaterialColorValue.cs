namespace Uncapped;

public class MaterialColorValue : IMaterialMetaValue
{
	[ColorUsage(True, True)]
	public Color Color; //Field offset: 0x10

	public MaterialColorValue() { }

}

