namespace Doozy.Runtime.Reactor.Reactions;

[Extension]
public static class Texture2DReactionExtensions
{

	[Extension]
	public static T AddOnFrameChangedCallback(T target, ReactionCallback<Texture2D> callback) { }

	[Extension]
	public static T AddOnValueChangedCallback(T target, ReactionCallback<Int32> callback) { }

	[Extension]
	public static T ClearGetter(T target) { }

	[Extension]
	public static T ClearOnFrameChangedCallback(T target) { }

	[Extension]
	public static T ClearOnValueChangedCallback(T target) { }

	[Extension]
	public static T ClearSetter(T target) { }

	[Extension]
	public static T SetGetter(T target, PropertyGetter<Texture2D> getter) { }

	[Extension]
	public static T SetOnFrameChangedCallback(T target, ReactionCallback<Texture2D> callback) { }

	[Extension]
	public static T SetOnValueChangedCallback(T target, ReactionCallback<Int32> callback) { }

	[Extension]
	public static T SetSetter(T target, PropertySetter<Texture2D> setter) { }

}

