namespace Uncapped;

[AttributeUsage(AttributeTargets::Field (256))]
public class EnumDisplayOrderAttribute : Attribute
{
	public int Order; //Field offset: 0x10

	public EnumDisplayOrderAttribute(int order) { }

}

