namespace Animancer.Units;

[Conditional("UNITY_EDITOR")]
public sealed class AnimationTimeAttribute : UnitsAttribute
{
	internal enum Units
	{
		Normalized = 0,
		Seconds = 1,
		Frames = 2,
	}

	public const string Tooltip = "x = Normalized, s = Seconds, f = Frame"; //Field offset: 0x0

	public AnimationTimeAttribute(Units units) { }

}

