namespace Doozy.Runtime.Common.Attributes;

[AttributeUsage(896)]
public class ClearOnReloadAttribute : Attribute
{
	public readonly object ValueOnReload; //Field offset: 0x10
	public readonly bool CreateNewInstance; //Field offset: 0x18

	public ClearOnReloadAttribute() { }

	public ClearOnReloadAttribute(object resetValue) { }

	public ClearOnReloadAttribute(bool newInstance) { }

}

