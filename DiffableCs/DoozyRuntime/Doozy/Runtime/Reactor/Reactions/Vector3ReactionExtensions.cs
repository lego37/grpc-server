namespace Doozy.Runtime.Reactor.Reactions;

[Extension]
public static class Vector3ReactionExtensions
{

	[Extension]
	public static T AddOnValueChangedCallback(T target, ReactionCallback<Vector3> callback) { }

	[Extension]
	public static T ClearGetter(T target) { }

	[Extension]
	public static T ClearOnValueChangedCallback(T target) { }

	[Extension]
	public static T ClearSetter(T target) { }

	[Extension]
	public static T SetGetter(T target, PropertyGetter<Vector3> getter) { }

	[Extension]
	public static T SetOnValueChangedCallback(T target, ReactionCallback<Vector3> callback) { }

	[Extension]
	public static T SetSetter(T target, PropertySetter<Vector3> setter) { }

}

