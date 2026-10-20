namespace UnityEngine.Rendering.HighDefinition;

[Extension]
public static class HDLightTypeExtension
{

	[Extension]
	public static bool IsArea(HDLightTypeAndShape type) { }

	[Extension]
	public static bool IsSpot(HDLightTypeAndShape type) { }

	[Extension]
	public static bool SupportsBakedOnly(HDLightTypeAndShape type) { }

	[Extension]
	public static bool SupportsMixed(HDLightTypeAndShape type) { }

	[Extension]
	public static bool SupportsRuntimeOnly(HDLightTypeAndShape type) { }

}

