namespace UnityEditor.Rendering.HighDefinition;

[Extension]
internal static class BaseUnlitAPI
{

	[Extension]
	public static void SetupBaseUnlitKeywords(Material material) { }

	[Extension]
	public static void SetupBaseUnlitPass(Material material) { }

	[Extension]
	public static void SetupMainTexForAlphaTestGI(Material material, string colorMapPropertyName, string colorPropertyName) { }

}

