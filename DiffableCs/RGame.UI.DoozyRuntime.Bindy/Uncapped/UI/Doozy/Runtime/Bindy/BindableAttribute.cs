namespace Uncapped.UI.Doozy.Runtime.Bindy;

[AttributeUsage(AttributeTargets::Property (128))]
[Conditional("UNITY_EDITOR")]
[IncludeMyAttributes]
public sealed class BindableAttribute : Attribute
{

	public BindableAttribute() { }

}

