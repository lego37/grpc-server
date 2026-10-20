namespace Animancer;

[Extension]
public static class Validate
{
	internal enum Value
	{
		Any = 0,
		ZeroToOne = 1,
		IsNotNegative = 2,
		IsFinite = 3,
		IsFiniteOrNaN = 4,
	}


	[Conditional("UNITY_ASSERTIONS")]
	public static void AssertCanRemoveChild(AnimancerState state, IList<AnimancerState> childStates, int childCount) { }

	[Conditional("UNITY_ASSERTIONS")]
	public static void AssertNotLegacy(AnimationClip clip) { }

	[Conditional("UNITY_ASSERTIONS")]
	public static void AssertPlayable(AnimancerNode node) { }

	[Conditional("UNITY_ASSERTIONS")]
	public static void AssertRoot(AnimancerNode node, AnimancerPlayable root) { }

	[Conditional("UNITY_ASSERTIONS")]
	[Extension]
	public static void Disable(OptionalWarning type) { }

	[Conditional("UNITY_ASSERTIONS")]
	[Extension]
	public static void Enable(OptionalWarning type) { }

	[Conditional("UNITY_ASSERTIONS")]
	[Extension]
	public static void Log(OptionalWarning type, string message, object context = null) { }

	[Conditional("UNITY_ASSERTIONS")]
	[Extension]
	public static void SetEnabled(OptionalWarning type, bool enable) { }

	public static void ValueRule(ref float value, Value rule) { }

}

