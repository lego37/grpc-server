namespace Doozy.Runtime.Common.Extensions;

[Extension]
public static class FloatExtensions
{
	public const float k_Tolerance = 0,0001; //Field offset: 0x0

	[Extension]
	public static float Abs(float target) { }

	[Extension]
	public static bool Approximately(float target, float otherValue) { }

	[Extension]
	public static bool Approximately(float target, float otherValue, float tolerance) { }

	[Extension]
	public static float Clamp(float target, float min, float max) { }

	[Extension]
	public static float Clamp01(float target) { }

	[Extension]
	public static bool CloseTo(float target, float otherValue, float tolerance) { }

	[Extension]
	public static float Round(float target, int decimals = 1) { }

	[Extension]
	public static float RoundToMultiple(float target, float multiple) { }

	[Extension]
	public static float RoundToMultiple(float target, int multiple) { }

	[Extension]
	public static float RoundToMultiple(float target, float multiple, float offset) { }

}

