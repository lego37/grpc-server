namespace Doozy.Runtime.Reactor.Reactions;

[Extension]
public static class ColorReactionExtensions
{

	[Extension]
	public static T AddOnValueChangedCallback(T target, ReactionCallback<Color> callback) { }

	[Extension]
	public static T ClearGetter(T target) { }

	[Extension]
	public static T ClearOnValueChangedCallback(T target) { }

	[Extension]
	public static T ClearSetter(T target) { }

	[Extension]
	public static T SetGetter(T target, PropertyGetter<Color> getter) { }

	[Extension]
	public static T SetOnValueChangedCallback(T target, ReactionCallback<Color> callback) { }

	[Extension]
	public static T SetSetter(T target, PropertySetter<Color> setter) { }

}

