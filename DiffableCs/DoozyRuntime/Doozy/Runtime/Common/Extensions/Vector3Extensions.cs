namespace Doozy.Runtime.Common.Extensions;

[Extension]
public static class Vector3Extensions
{

	[Extension]
	public static bool Approximately(Vector3 target, Vector3 other) { }

	[Extension]
	public static Vector3 Clamp(Vector3 target, Vector3 min, Vector3 max) { }

	[Extension]
	public static Vector3 Clamp01(Vector3 target) { }

	public static float InverseLerp(Vector3 a, Vector3 b, Vector3 value) { }

	[Extension]
	public static Vector3 Round(Vector3 target, int decimals = 1) { }

}

