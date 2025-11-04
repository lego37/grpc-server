namespace Uncapped;

[Extension]
public static class SimFlatBufferExtensions
{

	[Extension]
	public static float Percent(ValueTuple<Int32, Int32> value) { }

	[Extension]
	public static float PercentClamped(ValueTuple<Int32, Int32> value) { }

	[Extension]
	public static Color ToUnityColor(Color color) { }

	[Extension]
	public static Vector3 ToUnityVector(Vec3 vec3, Perspective mapPerspective) { }

}

