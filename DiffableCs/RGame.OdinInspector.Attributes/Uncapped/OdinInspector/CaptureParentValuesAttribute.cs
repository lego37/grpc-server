namespace Uncapped.OdinInspector;

[AttributeUsage(384)]
[Conditional("UNITY_EDITOR")]
public sealed class CaptureParentValuesAttribute : Attribute
{

	public CaptureParentValuesAttribute() { }

}

