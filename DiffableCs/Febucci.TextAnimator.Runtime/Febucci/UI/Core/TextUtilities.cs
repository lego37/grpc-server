namespace Febucci.UI.Core;

[Extension]
public static class TextUtilities
{
	public const int verticesPerChar = 4; //Field offset: 0x0
	public const int fakeRandomsCount = 25; //Field offset: 0x0
	internal static Vector3[] fakeRandoms; //Field offset: 0x0
	private static bool initialized; //Field offset: 0x8

	public static Vector3[] FakeRandoms
	{
		 get { } //Length: 59
	}

	[Extension]
	public static float CalculateCurveDuration(AnimationCurve curve) { }

	public static Vector3[] get_FakeRandoms() { }

	[Extension]
	public static Vector3 GetMiddlePos(Vector3[] vec) { }

	internal static void Initialize() { }

	[Extension]
	public static void LerpUnclamped(Vector3[] vec, Vector3 target, float pct) { }

	[Extension]
	public static void LerpUnclamped(Color32[] col, Color32 target, float pct) { }

	[Extension]
	public static void MoveChar(Vector3[] vec, Vector3 dir) { }

	[Extension]
	public static Vector3 RotateAround(Vector3 vec, Vector2 center, float rotDegrees) { }

	[Extension]
	public static void RotateChar(Vector3[] vec, float angle) { }

	[Extension]
	public static void RotateChar(Vector3[] vec, float angle, Vector3 pivot) { }

	[Extension]
	public static void SetChar(Vector3[] vec, Vector3 pos) { }

	[Extension]
	public static void SetColor(Color32[] col, Color32 target) { }

}

