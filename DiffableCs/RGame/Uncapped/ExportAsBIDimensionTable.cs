namespace Uncapped;

[AttributeUsage(20)]
[Conditional("UNITY_EDITOR")]
public class ExportAsBIDimensionTable : Attribute
{

	public ExportAsBIDimensionTable() { }

}

