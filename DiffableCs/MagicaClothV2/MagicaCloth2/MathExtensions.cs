namespace MagicaCloth2;

[Extension]
public static class MathExtensions
{

	[Extension]
	public static float EvaluateCurve(in float4x4 m, float time) { }

	[Extension]
	public static float EvaluateCurveClamp01(in float4x4 m, float time) { }

	[Extension]
	public static float GetValue(in float4x4 m, int index) { }

	[Extension]
	public static void SetValue(ref float4x4 m, int index, float value) { }

}

