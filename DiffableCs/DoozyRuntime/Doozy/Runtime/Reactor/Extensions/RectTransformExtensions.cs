namespace Doozy.Runtime.Reactor.Extensions;

[Extension]
public static class RectTransformExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public RectTransform target; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal Vector3 <AnchorPosition3DReaction>b__0() { }

		internal void <AnchorPosition3DReaction>b__1(Vector3 value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public RectTransform target; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal Vector3 <RotationReaction>b__0() { }

		internal void <RotationReaction>b__1(Vector3 value) { }

	}


	[Extension]
	public static Vector3Reaction AnchorPosition3DReaction(RectTransform target, Vector3 targetValue, float duration, bool relative) { }

	[Extension]
	public static Vector3Reaction RotationReaction(RectTransform target, Vector3 targetValue, float duration, bool relative) { }

}

