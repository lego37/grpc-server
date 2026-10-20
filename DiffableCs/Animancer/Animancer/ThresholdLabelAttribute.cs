namespace Animancer;

[AttributeUsage(268, Inherited = True)]
[Conditional("UNITY_EDITOR")]
public sealed class ThresholdLabelAttribute : Attribute
{

	public ThresholdLabelAttribute(string label) { }

}

