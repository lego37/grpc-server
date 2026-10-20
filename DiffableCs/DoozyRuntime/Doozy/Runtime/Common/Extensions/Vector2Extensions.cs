namespace Doozy.Runtime.Common.Extensions;

[Extension]
public static class Vector2Extensions
{

	[Extension]
	public static bool Approximately(Vector2 target, Vector2 other) { }

	[Extension]
	public static Vector2 Clamp(Vector2 target, Vector2 min, Vector2 max) { }

	[Extension]
	public static Vector2 Clamp01(Vector2 target) { }

	public static float InverseLerp(Vector2 a, Vector2 b, Vector2 value) { }

	[Extension]
	public static Vector2 Round(Vector2 target, int decimals = 1) { }

}

