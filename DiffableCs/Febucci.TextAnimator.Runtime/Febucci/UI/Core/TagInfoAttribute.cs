namespace Febucci.UI.Core;

[AttributeUsage(AttributeTargets::Class (4))]
public class TagInfoAttribute : Attribute
{
	public readonly string tagID; //Field offset: 0x10

	public TagInfoAttribute(string tagID) { }

}

