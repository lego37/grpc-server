namespace Uncapped.OdinInspector;

[AttributeUsage(384)]
[Conditional("UNITY_EDITOR")]
[IncludeMyAttributes]
public class HexNumericAttribute : Attribute
{

	public HexNumericAttribute() { }

}

