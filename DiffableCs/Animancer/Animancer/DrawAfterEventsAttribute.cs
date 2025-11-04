namespace Animancer;

[AttributeUsage(AttributeTargets::Field (256))]
[Conditional("UNITY_EDITOR")]
public sealed class DrawAfterEventsAttribute : Attribute
{

	public DrawAfterEventsAttribute() { }

}

