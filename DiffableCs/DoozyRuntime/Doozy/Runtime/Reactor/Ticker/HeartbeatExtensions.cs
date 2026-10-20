namespace Doozy.Runtime.Reactor.Ticker;

[Extension]
public static class HeartbeatExtensions
{

	[Extension]
	public static T AddOnTickCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T ClearOnTickCallback(T target) { }

	[Extension]
	public static T RemoveOnTickCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T SetOnTickCallback(T target, ReactionCallback callback) { }

}

