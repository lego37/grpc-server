namespace Uncapped.UI.Doozy.Runtime.Bindy;

[AttributeUsage(12)]
[Conditional("UNITY_EDITOR")]
public sealed class BindSourceAttribute : Attribute
{

	public BindSourceAttribute() { }

}

