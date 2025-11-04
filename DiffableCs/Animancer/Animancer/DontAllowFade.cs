namespace Animancer;

public class DontAllowFade : Key, IUpdatable, IListItem
{

	public DontAllowFade() { }

	private override void Animancer.IUpdatable.Update() { }

	[Conditional("UNITY_ASSERTIONS")]
	public static void Assert(AnimancerPlayable animancer) { }

	private static void Validate(AnimancerNode node) { }

}

