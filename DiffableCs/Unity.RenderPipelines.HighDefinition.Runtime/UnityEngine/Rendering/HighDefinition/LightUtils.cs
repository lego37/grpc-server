namespace UnityEngine.Rendering.HighDefinition;

internal class LightUtils
{

	private static float s_EvToLuminanceFactor
	{
		private get { } //Length: 112
	}

	private static float s_LuminanceToEvFactor
	{
		private get { } //Length: 104
	}

	public LightUtils() { }

	public static void CalculateAnglesForPyramid(float aspectRatio, float spotAngle, out float angleA, out float angleB) { }

	public static float CalculateLineLightLumenToLuminance(float intensity, float lineWidth) { }

	public static float CalculateLineLightLuminanceToLumen(float intensity, float lineWidth) { }

	public static float ConvertAreaLightEvToLumen(AreaLightShape AreaLightShape, float ev, float width, float height) { }

	public static float ConvertAreaLightLumenToEv(AreaLightShape AreaLightShape, float lumen, float width, float height) { }

	public static float ConvertAreaLightLumenToLuminance(AreaLightShape areaLightShape, float lumen, float width, float height = 0) { }

	public static float ConvertAreaLightLuminanceToLumen(AreaLightShape areaLightShape, float luminance, float width, float height = 0) { }

	public static float ConvertCandelaToEv(float candela) { }

	public static float ConvertCandelaToLux(float candela, float distance) { }

	public static float ConvertDiscLightLumenToLuminance(float intensity, float discRadius) { }

	public static float ConvertDiscLightLuminanceToLumen(float intensity, float discRadius) { }

	public static float ConvertEvToCandela(float ev) { }

	public static float ConvertEvToLuminance(float ev) { }

	public static float ConvertEvToLux(float ev, float distance) { }

	public static float ConvertFrustrumLightCandelaToLumen(float intensity, float angleA, float angleB) { }

	public static float ConvertFrustrumLightLumenToCandela(float intensity, float angleA, float angleB) { }

	internal static void ConvertLightIntensity(LightUnit oldLightUnit, LightUnit newLightUnit, HDAdditionalLightData hdLight, Light light) { }

	public static float ConvertLuminanceToEv(float luminance) { }

	public static float ConvertLuxToCandela(float lux, float distance) { }

	public static float ConvertLuxToEv(float lux, float distance) { }

	public static float ConvertPointLightCandelaToLumen(float intensity) { }

	public static float ConvertPointLightLumenToCandela(float intensity) { }

	public static float ConvertPunctualLightCandelaToLumen(HDLightType lightType, SpotLightShape spotLightShape, float candela, bool enableSpotReflector, float spotAngle, float aspectRatio) { }

	public static float ConvertPunctualLightEvToLumen(HDLightType lightType, SpotLightShape spotLightShape, float ev, bool enableSpotReflector, float spotAngle, float aspectRatio) { }

	public static float ConvertPunctualLightLumenToCandela(HDLightType lightType, float lumen, float initialIntensity, bool enableSpotReflector) { }

	public static float ConvertPunctualLightLumenToEv(HDLightType lightType, float lumen, float initialIntensity, bool enableSpotReflector) { }

	public static float ConvertPunctualLightLumenToLux(HDLightType lightType, float lumen, float initialIntensity, bool enableSpotReflector, float distance) { }

	public static float ConvertPunctualLightLuxToLumen(HDLightType lightType, SpotLightShape spotLightShape, float lux, bool enableSpotReflector, float spotAngle, float aspectRatio, float distance) { }

	public static float ConvertRectLightLumenToLuminance(float intensity, float width, float height) { }

	public static float ConvertRectLightLuminanceToLumen(float intensity, float width, float height) { }

	public static float ConvertSphereLightLumenToLuminance(float intensity, float sphereRadius) { }

	public static float ConvertSphereLightLuminanceToLumen(float intensity, float sphereRadius) { }

	public static float ConvertSpotLightCandelaToLumen(float intensity, float angle, bool exact) { }

	public static float ConvertSpotLightLumenToCandela(float intensity, float angle, bool exact) { }

	internal static Color EvaluateLightColor(Light light, HDAdditionalLightData hdLight) { }

	private static float get_s_EvToLuminanceFactor() { }

	private static float get_s_LuminanceToEvFactor() { }

}

