namespace Uncapped.UI;

[AttributeUsage(AttributeTargets::Method (64))]
[Conditional("UNITY_EDITOR")]
public class UnityEventCallbackAttribute : Attribute
{

	public UnityEventCallbackAttribute() { }

}

