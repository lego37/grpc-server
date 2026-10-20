namespace Doozy.Runtime.Colors;

[Extension]
public static class ColorExtensions
{

	[Extension]
	public static float Alpha(Color target) { }

	[Extension]
	public static Color From256(Color target, int r, int g, int b, float a = 1) { }

	[Extension]
	public static float GetHSLHue(Color target, bool factorize = false) { }

	[Extension]
	public static float GetHSLLightness(Color target) { }

	[Extension]
	public static float GetHSLSaturation(Color target) { }

	[Extension]
	public static float GetHSVHue(Color target, bool factorize = false) { }

	[Extension]
	public static float GetHSVSaturation(Color target) { }

	[Extension]
	public static float GetHSVValue(Color target) { }

	[Extension]
	public static float Hue(Color target, bool factorize = false) { }

	[Extension]
	public static float Luminosity(Color target) { }

	[Extension]
	public static float MaxRGB(Color target) { }

	[Extension]
	public static float MinRGB(Color target) { }

	[Extension]
	public static Color MixedWithColor(Color target, Color other) { }

	[Extension]
	public static float Saturation(Color target) { }

	[Extension]
	public static Color SetHSLHue(Color target, int factorizedHue) { }

	[Extension]
	public static Color SetHSLHue(Color target, float hue) { }

	[Extension]
	public static Color SetHSLLightness(Color target, float lightness) { }

	[Extension]
	public static Color SetHSLSaturation(Color target, float saturation) { }

	[Extension]
	public static Color SetHSVHue(Color target, float hue) { }

	[Extension]
	public static Color SetHSVHue(Color target, int factorizedHue) { }

	[Extension]
	public static Color SetHSVSaturation(Color target, float saturation) { }

	[Extension]
	public static Color SetHSVValue(Color target, float value) { }

	[Extension]
	public static HSL ToHSL(Color target) { }

	[Extension]
	public static HSV ToHSV(Color target) { }

	[Extension]
	public static RGB ToRGB(Color target) { }

	[Extension]
	public static Color WithAlpha(Color target, float alpha) { }

	[Extension]
	public static Color WithRGBShade(Color target, float factor) { }

	[Extension]
	public static Color WithRGBTint(Color target, float factor) { }

}

