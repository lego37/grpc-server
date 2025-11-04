namespace System;

public static class MathF
{
	private static Single[] roundPower10Single; //Field offset: 0x0
	private static float singleRoundLimit; //Field offset: 0x8

	private static MathF() { }

	public static float Abs(float x) { }

	public static float Acos(float x) { }

	public static float Asin(float x) { }

	public static float Atan(float x) { }

	public static float Atan2(float y, float x) { }

	public static float Ceiling(float x) { }

	private static float CopySign(float x, float y) { }

	public static float Cos(float x) { }

	public static float Cosh(float x) { }

	public static float Floor(float x) { }

	private static float FMod(float x, float y) { }

	public static float IEEERemainder(float x, float y) { }

	public static float Log(float x) { }

	public static float Log(float x, float y) { }

	public static float Log10(float x) { }

	public static float Max(float x, float y) { }

	public static float Min(float x, float y) { }

	private static float ModF(float x, Single* intptr) { }

	[Intrinsic]
	public static float Round(float x) { }

	public static float Round(float x, int digits, MidpointRounding mode) { }

	public static float Round(float x, MidpointRounding mode) { }

	public static float Round(float x, int digits) { }

	public static int Sign(float x) { }

	public static float Sinh(float x) { }

	public static float Sqrt(float x) { }

	public static float Tan(float x) { }

	public static float Tanh(float x) { }

	public static float Truncate(float x) { }

}

