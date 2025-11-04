namespace UnityEngine.UI.Extensions;

[Extension]
public static class ExtensionMethods
{

	[Extension]
	public static T Clamp(T value, T min, T max) { }

	[Extension]
	public static T GetOrAddComponent(GameObject child) { }

	[Extension]
	public static bool IsPrefab(GameObject gameObject) { }

}

