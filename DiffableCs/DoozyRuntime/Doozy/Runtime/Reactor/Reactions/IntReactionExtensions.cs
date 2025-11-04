namespace Doozy.Runtime.Reactor.Reactions;

[Extension]
public static class IntReactionExtensions
{

	[Extension]
	public static T AddOnValueChangedCallback(T target, ReactionCallback<Int32> callback) { }

	[Extension]
	public static T ClearGetter(T target) { }

	[Extension]
	public static T ClearOnValueChangedCallback(T target) { }

	[Extension]
	public static T ClearSetter(T target) { }

	[Extension]
	public static T SetGetter(T target, PropertyGetter<Int32> getter) { }

	[Extension]
	public static T SetOnValueChangedCallback(T target, ReactionCallback<Int32> callback) { }

	[Extension]
	public static T SetSetter(T target, PropertySetter<Int32> setter) { }

}

