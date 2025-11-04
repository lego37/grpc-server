namespace Animancer;

[AttributeUsage(268, Inherited = True)]
[Conditional("UNITY_EDITOR")]
public sealed class EventNamesAttribute : Attribute
{

	public EventNamesAttribute(String[] names) { }

	public EventNamesAttribute(Type type) { }

	public EventNamesAttribute(Type type, string name) { }

}

