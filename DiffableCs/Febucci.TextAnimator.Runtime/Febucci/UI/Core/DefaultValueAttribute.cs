namespace Febucci.UI.Core;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True, Inherited = True)]
public class DefaultValueAttribute : Attribute
{
	public readonly string variableName; //Field offset: 0x10
	public readonly float variableValue; //Field offset: 0x18

	public DefaultValueAttribute(string variableName, float variableValue) { }

}

