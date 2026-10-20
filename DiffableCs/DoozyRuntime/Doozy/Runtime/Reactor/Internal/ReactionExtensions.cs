namespace Doozy.Runtime.Reactor.Internal;

[Extension]
public static class ReactionExtensions
{

	[Extension]
	public static T AddOnFinishCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T AddOnLoopCallback(T target, ReactionLoopCallback callback) { }

	[Extension]
	public static T AddOnPauseCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T AddOnPlayCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T AddOnResumeCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T AddOnStopCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T AddOnUpdateCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T ApplyReactionSettings(T target, ReactionSettings settings) { }

	[Extension]
	public static T ClearAllIds(T target) { }

	[Extension]
	public static T ClearCallbacks(T target) { }

	[Extension]
	public static T ClearIntId(T target) { }

	[Extension]
	public static T ClearObjectId(T target) { }

	[Extension]
	public static T ClearOnFinishCallback(T target) { }

	[Extension]
	public static T ClearOnLoopCallback(T target) { }

	[Extension]
	public static T ClearOnPauseCallback(T target) { }

	[Extension]
	public static T ClearOnPlayCallback(T target) { }

	[Extension]
	public static T ClearOnResumeCallback(T target) { }

	[Extension]
	public static T ClearOnStopCallback(T target) { }

	[Extension]
	public static T ClearOnUpdateCallback(T target) { }

	[Extension]
	public static T ClearStringId(T target) { }

	[Extension]
	public static T ClearTargetObject(T target) { }

	[Extension]
	public static T SetAnimationCurve(T target, AnimationCurve curve) { }

	[Extension]
	public static T SetDirection(T target, PlayDirection playDirection) { }

	[Extension]
	public static T SetDuration(T target, float duration) { }

	[Extension]
	public static T SetEase(T target, Ease ease) { }

	[Extension]
	public static T SetEaseMode(T target, EaseMode easeMode) { }

	[Extension]
	public static T SetIntId(T target, int intId) { }

	[Extension]
	public static T SetLoopDelay(T target, float loopDelay) { }

	[Extension]
	public static T SetLoops(T target, int numberOfLoops) { }

	[Extension]
	public static T SetObjectId(T target, object objectId) { }

	[Extension]
	public static T SetOnFinishCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T SetOnLoopCallback(T target, ReactionLoopCallback callback) { }

	[Extension]
	public static T SetOnPauseCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T SetOnPlayCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T SetOnResumeCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T SetOnStopCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T SetOnUpdateCallback(T target, ReactionCallback callback) { }

	[Extension]
	public static T SetPlayMode(T target, PlayMode playMode) { }

	[Extension]
	public static T SetRandomDuration(T target, float min, float max, bool useRandomValue = true) { }

	[Extension]
	public static T SetRandomLoopDelay(T target, float min, float max, bool useRandomValue = true) { }

	[Extension]
	public static T SetRandomLoops(T target, int min, int max, bool useRandomValue = true) { }

	[Extension]
	public static T SetRandomStartDelay(T target, float min, float max, bool useRandomValue = true) { }

	[Extension]
	public static T SetReactionSettings(T target, ReactionSettings settings) { }

	[Extension]
	public static T SetRuntimeHeartbeat(T target) { }

	[Extension]
	public static T SetStartDelay(T target, float startDelay) { }

	[Extension]
	public static T SetStringId(T target, string stringId) { }

	[Extension]
	public static T SetTargetObject(T target, object targetObject) { }

}

