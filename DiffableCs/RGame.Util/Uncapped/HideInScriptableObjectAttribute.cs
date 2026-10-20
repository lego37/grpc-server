namespace Uncapped;

[AttributeUsage(384, AllowMultiple = False)]
public class HideInScriptableObjectAttribute : Attribute
{
	public Type ScriptableObjectClassType; //Field offset: 0x10

	public HideInScriptableObjectAttribute(Type scriptableObjectClassType) { }

	public HideInScriptableObjectAttribute() { }

}

