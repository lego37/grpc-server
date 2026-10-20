namespace Uncapped.OdinInspector;

[AttributeUsage(AttributeTargets::All (32767))]
[Conditional("UNITY_EDITOR")]
public sealed class HideColorEyeDropperAttribute : Attribute
{

	public HideColorEyeDropperAttribute() { }

}

