namespace Animancer;

public class ExitEvent : Key, IUpdatable, IListItem
{
	private Action _Callback; //Field offset: 0x18
	private AnimancerNode _Node; //Field offset: 0x20

	public ExitEvent() { }

	private override void Animancer.IUpdatable.Update() { }

	public static void Register(AnimancerNode node, Action callback) { }

	private void Release() { }

	public static bool Unregister(AnimancerPlayable animancer) { }

	public static bool Unregister(AnimancerNode node) { }

}

